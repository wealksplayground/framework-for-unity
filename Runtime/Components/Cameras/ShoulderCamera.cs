using UnityEngine;

namespace WealksPlayground.Components.Cameras.Runtime {
    /// <summary>
    /// Over-the-shoulder action camera: an orbital arm swung around a pivot that is pushed to the left or right of the
    /// subject, so the character sits off-center while the camera looks past its shoulder. Yaw and pitch come from
    /// <see cref="HandleInput"/>, the arm geometry is delegated to <see cref="CameraArm"/>, and obstructions are pulled
    /// in by a per-instance <see cref="CameraCollision"/>. The shoulder side can be swapped at any time by any external
    /// system through <see cref="SwapShoulder"/> / <see cref="SetShoulder"/>, independently of player input.
    /// </summary>
    /// <remarks>
    /// The lateral shift is measured along a stable horizontal axis derived purely from the current yaw (the orbit's
    /// horizontal right vector, with pitch excluded), so the shoulder stays consistently on the camera's left or right
    /// as the view orbits and never drifts when the camera tilts. The shift is baked into the arm pivot, which keeps
    /// the collision sweep honest: the resolver only slides the camera along the pivot-to-desired ray, so a collision
    /// correction never alters the configured lateral offset and never mutates the arm length. The pivot itself is
    /// eased with <see cref="Vector3.SmoothDamp"/> so position tracking stays smooth, while the arm and the collision
    /// sweep are then computed from that smoothed pivot so the resolver always acts on the real arm; orientation snaps
    /// to the focus each frame so aiming stays responsive, and a swap duration or follow time of 0 collapses to an
    /// instant change. All smoothing is framerate independent and no device is read here — the camera never knows the
    /// character's movement input.
    /// </remarks>
    [AddComponentMenu("Wealk's Playground/Cameras/ShoulderCamera")]
    public sealed class ShoulderCamera : CameraComponent {
        // Editor variables
        [Header("Arm")]
        [SerializeField]
        private float armLength = 3.5f;

        [Header("Yaw")]
        [SerializeField]
        private bool limitYaw = false;
        [SerializeField]
        private float minYaw = -180f;
        [SerializeField]
        private float maxYaw = 180f;

        [Header("Pitch")]
        [SerializeField]
        private float minPitch = -30f;
        [SerializeField]
        private float maxPitch = 60f;

        [Header("Look")]
        [SerializeField]
        private float lookSensitivity = 1f;
        [SerializeField]
        private bool invertY = false;

        [Header("Focus")]
        [SerializeField]
        private Vector3 focusOffset = new Vector3(0f, 1.6f, 0f);

        [Header("Shoulder")]
        [SerializeField]
        private bool startRightShoulder = true;
        [SerializeField]
        private float lateralOffsetMagnitude = 0.75f;
        [SerializeField]
        private float shoulderSwapDuration = 0.25f;

        [Header("Follow")]
        [SerializeField]
        private float followSmoothTime = 0.12f;

        [Header("Collision")]
        [SerializeField]
        private bool useCollision = true;
        [SerializeField]
        private LayerMask blockingMask = ~0;
        [SerializeField]
        private float collisionRadius = 0.25f;
        [SerializeField]
        private float collisionSafetyMargin = 0.1f;
        [SerializeField]
        private float collisionRetractionTime = 0.08f;
        [SerializeField]
        private float collisionRecoveryTime = 0.2f;

        // Private variables
        private CameraCollision cameraCollision;
        private Vector3 smoothedPivot;
        private Vector3 pivotVelocity;
        private float yaw;
        private float pitch;
        private float currentLateralDistance;
        private float lateralVelocity;
        private bool isRightShoulder;
        private bool isPivotInitialized;

        #region Public calls
        /// <summary>
        /// Applies a raw per-frame look delta: X accumulates into the orbit yaw (clamped or wrapped) and Y into the
        /// pitch, always clamped to the configured bounds. The delta is scaled by <see cref="lookSensitivity"/> and no
        /// device is read here, so any input source can drive the camera. The vertical axis honours <c>invertY</c>: by
        /// default upward input tilts the view up, and enabling it inverts the axis so upward input tilts the view down.
        /// </summary>
        /// <param name="input">Look delta where X is the yaw delta and Y is the pitch delta, in raw units.</param>
        public override void HandleInput(Vector2 input) {
            yaw = AccumulateYaw(yaw + input.x * lookSensitivity);
            pitch = Mathf.Clamp(pitch + input.y * lookSensitivity * (invertY ? 1f : -1f), minPitch, maxPitch);
        }

        /// <summary>
        /// Re-seeds the orbit to an absolute yaw and pitch, applying the same wrap/clamp rules as accumulated input.
        /// Useful for aligning the camera behind a target or restoring a saved orientation.
        /// </summary>
        /// <param name="newYaw">Absolute yaw in degrees.</param>
        /// <param name="newPitch">Absolute pitch in degrees, clamped to the configured bounds.</param>
        public void SetOrientation(float newYaw, float newPitch) {
            yaw = AccumulateYaw(newYaw);
            pitch = Mathf.Clamp(newPitch, minPitch, maxPitch);
        }

        /// <summary>
        /// Requests a swap to the opposite shoulder. The lateral offset eases over
        /// <see cref="shoulderSwapDuration"/> without resetting yaw, pitch, arm length, or the target.
        /// </summary>
        public void SwapShoulder() {
            SetShoulder(!isRightShoulder);
        }

        /// <summary>
        /// Requests a specific shoulder. The lateral offset eases toward the chosen side over
        /// <see cref="shoulderSwapDuration"/> while the camera keeps following and resolving collisions.
        /// </summary>
        /// <param name="rightShoulder">True for the right shoulder, false for the left.</param>
        public void SetShoulder(bool rightShoulder) {
            isRightShoulder = rightShoulder;
        }

        /// <summary>Sets the pivot offset relative to the target, shifting the point the arm orbits around and looks at. Use it to lower the framing while crouching or to re-frame at runtime.</summary>
        /// <param name="offset">World-space offset added to the target position to form the pivot.</param>
        public void SetFocusOffset(Vector3 offset) {
            focusOffset = offset;
        }
        #endregion

        #region Private methods
        private void UpdateLateralOffset(float deltaTime) {
            var targetDistance = isRightShoulder ? lateralOffsetMagnitude : -lateralOffsetMagnitude;
            if (shoulderSwapDuration > 0f) {
                currentLateralDistance = Mathf.SmoothDamp(currentLateralDistance, targetDistance, ref lateralVelocity, shoulderSwapDuration, Mathf.Infinity, deltaTime);
            } else {
                lateralVelocity = 0f;
                currentLateralDistance = targetDistance;
            }
        }

        private Vector3 SmoothFollow(Vector3 targetPivot, float deltaTime) {
            if (!isPivotInitialized)
                SeedPivot(targetPivot);

            if (followSmoothTime > 0f) {
                smoothedPivot = Vector3.SmoothDamp(smoothedPivot, targetPivot, ref pivotVelocity, followSmoothTime, Mathf.Infinity, deltaTime);
            } else {
                pivotVelocity = Vector3.zero;
                smoothedPivot = targetPivot;
            }

            return smoothedPivot;
        }

        private Vector3 ResolveCollision(Vector3 pivot, Vector3 desiredPosition, float deltaTime) {
            return useCollision ?
                cameraCollision.Resolve(pivot, desiredPosition, collisionRadius, collisionSafetyMargin, collisionRetractionTime, collisionRecoveryTime, blockingMask, Target, deltaTime) :
                desiredPosition;
        }

        private void SeedPivot(Vector3 targetPivot) {
            smoothedPivot = targetPivot;
            pivotVelocity = Vector3.zero;
            isPivotInitialized = true;
        }
        #endregion

        #region Auxiliar functions
        private float AccumulateYaw(float value) {
            return limitYaw ? Mathf.Clamp(value, minYaw, maxYaw) : NormalizeAngle(value);
        }

        private Vector3 CalculateLateralOffset() {
            // Derive the shift from yaw only (pitch excluded) so the shoulder stays horizontal and view-stable.
            var lateralAxis = CameraArm.CalculateRotation(yaw, 0f) * Vector3.right;
            return lateralAxis * currentLateralDistance;
        }

        private static float NormalizeAngle(float angle) {
            angle %= 360f;
            if (angle > 180f) return angle - 360f;
            if (angle < -180f) return angle + 360f;

            return angle;
        }
        #endregion

        #region Overridable methods
        /// <inheritdoc/>
        protected override void OnAwake() {
            cameraCollision = new CameraCollision();
            isRightShoulder = startRightShoulder;
            currentLateralDistance = isRightShoulder ? lateralOffsetMagnitude : -lateralOffsetMagnitude;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        /// <inheritdoc/>
        protected override void OnTargetChanged() {
            if (cameraCollision != null) cameraCollision.Reset();
            // Re-seed the pivot on the new target so it does not slide across the world during followSmoothTime.
            isPivotInitialized = false;
        }

        /// <inheritdoc/>
        protected override void UpdateCamera(float deltaTime) {
            UpdateLateralOffset(deltaTime);
            var targetPivot = Target.position + focusOffset + CalculateLateralOffset();
            var pivot = SmoothFollow(targetPivot, deltaTime);
            var desiredPosition = CameraArm.CalculatePosition(pivot, yaw, pitch, armLength);
            var finalPosition = ResolveCollision(pivot, desiredPosition, deltaTime);
            CameraTransform.SetPositionAndRotation(finalPosition, CameraArm.LookAtRotation(finalPosition, pivot, CameraArm.CalculateRotation(yaw, pitch)));
        }
        #endregion
    }
}
