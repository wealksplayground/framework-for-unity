using UnityEngine;

namespace WealksPlayground.Components.Cameras.Runtime {
    /// <summary>
    /// Classic third-person orbit camera: it swings around a pivot anchored to the target at a fixed arm length, with
    /// yaw orbiting horizontally and pitch tilting within configurable limits. Look input accumulates orientation
    /// instantly so aiming stays responsive, while the pivot follows the target's translation through
    /// <see cref="Vector3.SmoothDamp"/> so position tracking stays smooth and independent from the look response.
    /// </summary>
    /// <remarks>
    /// Geometry is delegated to <see cref="CameraArm"/> and clipping is resolved by a per-instance
    /// <see cref="CameraCollision"/>, so this component only owns orbit angles, follow state, and the optional
    /// auto-recenter timer. Collision retracts the arm without mutating <see cref="armLength"/>, and auto-recenter only
    /// engages after an idle delay with no look input, so it never fights the player while they actively aim. All
    /// smoothing is framerate-independent and collapses to an instant change when its time is zero.
    /// </remarks>
    [AddComponentMenu("Wealk's Playground/Cameras/ThirdPersonCamera")]
    public sealed class ThirdPersonCamera : CameraComponent {
        // Constants
        private const float INPUT_DEADZONE = 0.0001f;

        // Editor variables
        [Header("Arm settings")]
        [SerializeField]
        private float armLength = 4f;

        [Header("Orbit settings")]
        [SerializeField]
        private bool limitYaw = false;
        [SerializeField]
        private float minYaw = -180f;
        [SerializeField]
        private float maxYaw = 180f;
        [SerializeField]
        private float minPitch = -20f;
        [SerializeField]
        private float maxPitch = 60f;
        [SerializeField]
        private float lookSensitivity = 1f;
        [SerializeField]
        private bool invertY;

        [Header("Focus settings")]
        [SerializeField]
        private Vector3 focusOffset = new Vector3(0f, 1.5f, 0f);

        [Header("Follow settings")]
        [SerializeField]
        private float followSmoothTime = 0.12f;

        [Header("Auto-recenter settings")]
        [SerializeField]
        private bool enableAutoRecenter = false;
        [SerializeField]
        private float recenterDelay = 3f;
        [SerializeField]
        private float recenterSmoothTime = 0.5f;

        [Header("Collision settings")]
        [SerializeField]
        private bool enableCollision = true;
        [SerializeField]
        private LayerMask blockingMask = ~0;
        [SerializeField]
        private float sphereRadius = 0.25f;
        [SerializeField]
        private float safetyMargin = 0.1f;
        [SerializeField]
        private float retractionSmoothTime = 0.08f;
        [SerializeField]
        private float recoverySmoothTime = 0.2f;

        // Private variables
        private readonly CameraCollision collision = new CameraCollision();
        private float yaw;
        private float pitch;
        private float yawVelocity;
        private Vector3 smoothedPivot;
        private Vector3 pivotVelocity;
        private float timeSinceLastLook;
        private bool isPivotInitialized;

        #region Public calls
        /// <summary>
        /// Applies a raw per-frame look delta, scaling it by the configured sensitivity. The X component accumulates
        /// yaw (clamped when yaw is limited, otherwise wrapped to [-180, 180]); the Y component accumulates pitch,
        /// clamped to the configured range. The vertical axis honours <c>invertY</c>: by default upward input tilts
        /// the view up, and enabling it inverts the axis so upward input tilts the view down. Meaningful input also
        /// resets the auto-recenter idle timer.
        /// </summary>
        /// <param name="input">Look delta where X is yaw and Y is pitch, before sensitivity scaling.</param>
        public override void HandleInput(Vector2 input) {
            yaw = ApplyYawConstraint(yaw + input.x * lookSensitivity);
            pitch = Mathf.Clamp(pitch + input.y * lookSensitivity * (invertY ? 1f : -1f), minPitch, maxPitch);
            if (input.sqrMagnitude > INPUT_DEADZONE) {
                timeSinceLastLook = 0f;
                yawVelocity = 0f;
            }
        }

        /// <summary>
        /// Sets the orbit orientation directly, applying the same yaw constraint and pitch clamp as look input. Use it
        /// to initialize or reconfigure the camera without going through incremental deltas.
        /// </summary>
        /// <param name="yaw">Yaw in degrees around the target's vertical axis.</param>
        /// <param name="pitch">Pitch in degrees; clamped to the configured vertical limits.</param>
        public void SetOrientation(float yaw, float pitch) {
            this.yaw = ApplyYawConstraint(yaw);
            this.pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            yawVelocity = 0f;
            timeSinceLastLook = 0f;
        }
        #endregion

        #region Private methods
        private Vector3 ResolvePivot(float deltaTime) {
            var targetPivot = Target.position + focusOffset;
            if (isPivotInitialized) {
                smoothedPivot = Vector3.SmoothDamp(smoothedPivot, targetPivot, ref pivotVelocity, followSmoothTime, Mathf.Infinity, deltaTime);
            } else {
                smoothedPivot = targetPivot;
                isPivotInitialized = true;
            }

            return smoothedPivot;
        }

        private Vector3 ResolveCollision(Vector3 pivot, Vector3 desiredPosition, float deltaTime) {
            return enableCollision ? 
                collision.Resolve(pivot, desiredPosition, sphereRadius, safetyMargin, retractionSmoothTime, recoverySmoothTime, blockingMask, Target, deltaTime) : 
                desiredPosition;
        }

        private void ApplyAutoRecenter(float deltaTime) {
            // Only recenter yaw after the idle delay, so the camera eases behind the target without fighting active aiming.
            var isIdleLongEnough = enableAutoRecenter && timeSinceLastLook >= recenterDelay;
            if (isIdleLongEnough) {
                var targetYaw = Target.eulerAngles.y;
                yaw = ApplyYawConstraint(Mathf.SmoothDampAngle(yaw, targetYaw, ref yawVelocity, recenterSmoothTime, Mathf.Infinity, deltaTime));
            }
        }

        private float ApplyYawConstraint(float value) {
            return limitYaw ? Mathf.Clamp(value, minYaw, maxYaw) : NormalizeAngle(value);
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

        #region Overridable methods
        /// <inheritdoc/>
        protected override void OnTargetChanged() {
            collision.Reset();
            // Re-seed the pivot on the new target so it does not slide across the world during followSmoothTime.
            isPivotInitialized = false;
        }

        /// <inheritdoc/>
        protected override void UpdateCamera(float deltaTime) {
            timeSinceLastLook += deltaTime;
            ApplyAutoRecenter(deltaTime);

            var pivot = ResolvePivot(deltaTime);
            var desiredPosition = CameraArm.CalculatePosition(pivot, yaw, pitch, armLength);
            var finalPosition = ResolveCollision(pivot, desiredPosition, deltaTime);
            CameraTransform.SetPositionAndRotation(finalPosition, CameraArm.LookAtRotation(finalPosition, pivot, CameraArm.CalculateRotation(yaw, pitch)));
        }
        #endregion
    }
}
