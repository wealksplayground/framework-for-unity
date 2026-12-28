using UnityEngine;

namespace WealksPlayground.Components.Cameras.Runtime {
    /// <summary>
    /// Concrete <see cref="CameraComponent"/> for a first-person view. Unlike a character-coupled rig, this camera
    /// owns BOTH yaw and pitch: it accumulates look input into a desired orientation and drives its own transform,
    /// never touching the character. Any "body follows yaw" behaviour is wired externally from <see cref="Yaw"/>.
    /// Each frame it snaps to the target plus a configurable offset (no positional lag), applies the yaw/pitch
    /// orientation, and finally re-bases an integrated head-bob on top so the bob never accumulates or drifts.
    /// </summary>
    /// <remarks>
    /// Input is pushed in, never polled: <see cref="HandleInput"/> feeds a raw per-frame look delta and
    /// <see cref="SetMotion"/> feeds the normalized locomotion speed and grounded flag that gate the head-bob, so the
    /// camera reads no input device or rigidbody. Pitch is clamped to a configurable range and yaw is either free
    /// (wrapped) or clamped to a range. When <c>orientationSmoothing</c> is greater than zero both angles ease toward
    /// their target with framerate-independent <see cref="Mathf.SmoothDamp"/>; otherwise they snap. The integrated
    /// head-bob is a zero-mean vertical bounce plus a lateral roll while moving, blended with idle breathing and
    /// applied on top of the base pose, which is rebuilt each frame.
    /// </remarks>
    [AddComponentMenu("Wealk's Playground/Cameras/FirstPersonCamera")]
    public sealed class FirstPersonCamera : CameraComponent {
        // Public properties
        /// <summary>Current smoothed yaw in degrees; use it to drive an external body-follows-yaw coupling.</summary>
        public float Yaw => currentYaw;

        /// <summary>Current smoothed pitch in degrees.</summary>
        public float Pitch => currentPitch;

        // Constants
        private const float TWO_PI = Mathf.PI * 2f;
        private const float FOUR_PI = Mathf.PI * 4f;
        private const float MOVEMENT_THRESHOLD = 0.01f;

        // Editor variables
        [Header("Orientation settings")]
        [SerializeField]
        private bool freeYaw = true;
        [SerializeField]
        private float minYaw = -180f;
        [SerializeField]
        private float maxYaw = 180f;
        [SerializeField]
        private float minPitch = -80f;
        [SerializeField]
        private float maxPitch = 80f;
        [SerializeField]
        private float lookSensitivity = 1f;
        [SerializeField]
        private float orientationSmoothing;
        [SerializeField]
        private bool invertY;

        [Header("Position settings")]
        [SerializeField]
        private Vector3 positionOffset;

        [Header("Headbob settings")]
        [SerializeField]
        private float headbobMaxVerticalIntensity;
        [SerializeField]
        private float headbobMaxRoll;
        [SerializeField]
        private float headbobMaxSpeed;
        [SerializeField]
        private float headbobRandomness;
        [SerializeField]
        private float headbobSmoothing;

        [Header("Breathing settings")]
        [SerializeField]
        private float breathingIntensity;
        [SerializeField]
        private float breathingSpeed;

        // Private variables
        private float currentYaw;
        private float targetYaw;
        private float yawVelocity;
        private float currentPitch;
        private float targetPitch;
        private float pitchVelocity;
        private float walkPhase;
        private float breathPhase;
        private float currentVertical;
        private float currentRoll;
        private float verticalVelocity;
        private float rollVelocity;
        private float bobNormalizedSpeed;
        private bool bobCanBob;

        #region Public calls
        /// <summary>
        /// Accumulates the desired orientation from a raw per-frame look delta. The delta is scaled by the configured
        /// sensitivity; the X component adds to yaw (wrapped when free, otherwise clamped to its range) and the Y
        /// component adds to pitch, clamped to its range. The vertical axis honours <c>invertY</c>: by default upward
        /// input tilts the view up, and enabling it inverts the axis so upward input tilts the view down. The camera
        /// never reads an input device; a caller pushes the delta here.
        /// </summary>
        /// <param name="input">Raw look delta for this frame: X = horizontal (yaw), Y = vertical (pitch).</param>
        public override void HandleInput(Vector2 input) {
            targetYaw = ConstrainYaw(targetYaw + input.x * lookSensitivity);
            targetPitch = Mathf.Clamp(targetPitch + input.y * lookSensitivity * (invertY ? 1f : -1f), minPitch, maxPitch);
        }

        /// <summary>
        /// Sets the desired orientation directly, bypassing smoothing so the camera assumes it immediately. Pitch is
        /// clamped to its range and yaw is wrapped or clamped like <see cref="HandleInput"/>. Use it to initialize or
        /// reconfigure the view (e.g. aligning to a spawn facing) without a visible ease from the previous pose.
        /// </summary>
        /// <param name="yaw">Desired yaw in degrees.</param>
        /// <param name="pitch">Desired pitch in degrees.</param>
        public void SetOrientation(float yaw, float pitch) {
            targetYaw = ConstrainYaw(yaw);
            targetPitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            currentYaw = targetYaw;
            currentPitch = targetPitch;
            yawVelocity = 0f;
            pitchVelocity = 0f;
        }

        /// <summary>
        /// Feeds the locomotion state that gates the integrated head-bob, mirroring how an external controller reports
        /// its grounded flag and normalized speed. The speed scales both the bob amplitude and frequency; when bobbing
        /// is disallowed the motion eases back to the base pose and its phases reset so it restarts from the center.
        /// </summary>
        /// <param name="normalizedSpeed">Locomotion speed scaled to the range [0, 1].</param>
        /// <param name="canBob">True to allow the head-bob and breathing; false to suppress them.</param>
        public void SetMotion(float normalizedSpeed, bool canBob) {
            bobNormalizedSpeed = normalizedSpeed;
            bobCanBob = canBob;
        }
        #endregion

        #region Protected methods
        /// <summary>Seeds the desired orientation from the camera's authored transform so it never snaps on the first frame.</summary>
        protected override void OnAwake() {
            var angles = CameraTransform.eulerAngles;
            SetOrientation(angles.y, NormalizeAngle(angles.x));
        }

        /// <summary>
        /// Builds the frame's camera pose: eases the orientation toward its target, snaps to the target plus offset,
        /// then advances and layers the head-bob on top of that clean base so it stays zero-mean and drift-free.
        /// </summary>
        /// <param name="deltaTime">Frame delta time in seconds; drives smoothing and head-bob phase advance.</param>
        protected override void UpdateCamera(float deltaTime) {
            AdvanceOrientation(deltaTime);
            ApplyBasePose();
            AdvanceHeadbob(deltaTime);
            ApplyHeadbob();
        }
        #endregion

        #region Private methods
        private void AdvanceOrientation(float deltaTime) {
            if (orientationSmoothing > 0f) {
                currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, orientationSmoothing, Mathf.Infinity, deltaTime);
                currentPitch = Mathf.SmoothDamp(currentPitch, targetPitch, ref pitchVelocity, orientationSmoothing, Mathf.Infinity, deltaTime);
            } else {
                currentYaw = targetYaw;
                currentPitch = targetPitch;
            }
        }

        private void ApplyBasePose() {
            CameraTransform.position = Target.position + Target.rotation * positionOffset;
            CameraTransform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        }

        private void AdvanceHeadbob(float deltaTime) {
            ComputeHeadbobTargets(deltaTime, out var targetVertical, out var targetRoll);
            currentVertical = headbobSmoothing > 0f ? Mathf.SmoothDamp(currentVertical, targetVertical, ref verticalVelocity, headbobSmoothing, Mathf.Infinity, deltaTime) : targetVertical;
            currentRoll = headbobSmoothing > 0f ? Mathf.SmoothDamp(currentRoll, targetRoll, ref rollVelocity, headbobSmoothing, Mathf.Infinity, deltaTime) : targetRoll;
        }

        private void ComputeHeadbobTargets(float deltaTime, out float targetVertical, out float targetRoll) {
            targetVertical = 0f;
            targetRoll = 0f;
            if (bobCanBob) {
                var normalizedIntensity = Mathf.Clamp01(bobNormalizedSpeed);
                AdvanceWalk(deltaTime, normalizedIntensity, ref targetVertical, ref targetRoll);
                AdvanceBreathing(deltaTime, normalizedIntensity, ref targetVertical);
            } else {
                walkPhase = 0f;
                breathPhase = 0f;
            }
        }

        private void AdvanceWalk(float deltaTime, float normalizedIntensity, ref float targetVertical, ref float targetRoll) {
            if (normalizedIntensity > MOVEMENT_THRESHOLD) {
                walkPhase += deltaTime * normalizedIntensity * headbobMaxSpeed;
                if (walkPhase > FOUR_PI) walkPhase -= FOUR_PI;

                var jitter = (Mathf.PerlinNoise(walkPhase, 0f) - 0.5f) * headbobRandomness;
                targetVertical = (Mathf.Sin(walkPhase) + jitter) * headbobMaxVerticalIntensity * normalizedIntensity;
                targetRoll = Mathf.Sin(walkPhase * 0.5f) * headbobMaxRoll * normalizedIntensity;
            } else {
                walkPhase = 0f;
            }
        }

        private void AdvanceBreathing(float deltaTime, float normalizedIntensity, ref float targetVertical) {
            breathPhase += deltaTime * breathingSpeed;
            if (breathPhase > TWO_PI) breathPhase -= TWO_PI;

            targetVertical += Mathf.Sin(breathPhase) * breathingIntensity * (1f - normalizedIntensity);
        }

        private void ApplyHeadbob() {
            CameraTransform.position += Vector3.up * currentVertical;
            CameraTransform.rotation *= Quaternion.Euler(0f, 0f, currentRoll);
        }

        private float ConstrainYaw(float yaw) {
            return freeYaw ? NormalizeAngle(yaw) : Mathf.Clamp(yaw, minYaw, maxYaw);
        }
        #endregion

        #region Auxiliar functions
        private static float NormalizeAngle(float angle) {
            angle %= 360f;
            if (angle > 180f) return angle - 360f;
            if (angle < -180f) return angle + 360f;

            return angle;
        }
        #endregion
    }
}
