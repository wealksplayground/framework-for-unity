using UnityEngine;

namespace WealksPlayground.Components.Cameras.Runtime {
    /// <summary>
    /// Concrete <see cref="CameraComponent"/> that frames the target from a fixed overhead arm, covering both
    /// near-vertical top-down and angled isometric setups. The camera rides the end of an arm swung around a pivot
    /// (the target position plus a focus offset); the arm's length and its yaw and pitch define the framing, and the
    /// pivot-to-camera distance always equals the arm length regardless of the angles. The camera adopts the arm's
    /// rotation, so it always looks straight at the pivot. Every framing change and the target following ease with
    /// framerate-independent smoothing.
    /// </summary>
    /// <remarks>
    /// This camera takes no player orientation input: the arm angles come solely from the inspector or the runtime
    /// setters, so external systems drive any re-framing. The smoothed state — pivot, arm length, and both angles — is
    /// seeded on the first update so the camera never eases out from an uninitialized pose, mirroring the collision
    /// resolver's seeding. A smoothing time of 0 collapses every eased value to an instant change. Because the position
    /// is recomputed from the smoothed arm each frame, the distance invariant holds even mid-transition.
    /// </remarks>
    [AddComponentMenu("Wealk's Playground/Cameras/TopDownCamera")]
    public sealed class TopDownCamera : CameraComponent {
        // Constants
        private const float MIN_VERTICAL_ANGLE = 1f;
        private const float MAX_VERTICAL_ANGLE = 89f;

        // Editor variables
        [Header("Arm settings")]
        [SerializeField]
        private float armLength = 12f;
        [SerializeField]
        private float horizontalAngle = 45f;
        [SerializeField]
        private float verticalAngle = 50f;

        [Header("Focus settings")]
        [SerializeField]
        private Vector3 focusOffset;

        [Header("Smoothing settings")]
        [SerializeField]
        private float followSmoothTime = 0.2f;

        // Private variables
        private Vector3 currentPivot;
        private Vector3 pivotVelocity;
        private float currentArmLength;
        private float currentHorizontalAngle;
        private float currentVerticalAngle;
        private float armLengthVelocity;
        private float horizontalVelocity;
        private float verticalVelocity;
        private bool isInitialized;

        #region Public calls
        /// <summary>Does nothing: this camera takes no player orientation input.</summary>
        /// <param name="inputDelta">Ignored.</param>
        public override void HandleInput(Vector2 inputDelta) {

        }

        /// <summary>
        /// Sets the arm length (pivot-to-camera distance) the camera eases toward. Negative values are invalid and
        /// clamped to zero, honoring the arm's distance-invariant contract.
        /// </summary>
        /// <param name="length">Desired arm length in world units; clamped to be non-negative.</param>
        public void SetArmLength(float length) {
            armLength = ClampArmLength(length);
        }

        /// <summary>Sets the arm yaw the camera eases toward; any value is valid since yaw wraps around the vertical axis.</summary>
        /// <param name="angle">Desired yaw in degrees.</param>
        public void SetHorizontalAngle(float angle) {
            horizontalAngle = angle;
        }

        /// <summary>Sets the arm pitch the camera eases toward, clamped to a downward-looking range.</summary>
        /// <param name="angle">Desired pitch in degrees; clamped between the near-horizontal and near-vertical limits.</param>
        public void SetVerticalAngle(float angle) {
            verticalAngle = ClampVerticalAngle(angle);
        }

        /// <summary>Sets the pivot offset relative to the target, shifting the point the arm swings around and looks at.</summary>
        /// <param name="offset">World-space offset added to the target position to form the pivot.</param>
        public void SetFocusOffset(Vector3 offset) {
            focusOffset = offset;
        }
        #endregion

        #region Protected methods
        /// <summary>Clears the smoothed state so the first <see cref="UpdateCamera"/> seeds it from the live target.</summary>
        protected override void OnAwake() {
            isInitialized = false;
        }

        /// <inheritdoc/>
        protected override void UpdateCamera(float deltaTime) {
            var targetPivot = Target.position + focusOffset;
            if (!isInitialized) SeedState(targetPivot);

            AdvanceSmoothing(targetPivot, deltaTime);

            var position = CameraArm.CalculatePosition(currentPivot, currentHorizontalAngle, currentVerticalAngle, currentArmLength);
            CameraTransform.SetPositionAndRotation(position, CameraArm.CalculateRotation(currentHorizontalAngle, currentVerticalAngle));
        }
        #endregion

        #region Private methods
        private void SeedState(Vector3 targetPivot) {
            SnapState(targetPivot, ClampArmLength(armLength), ClampVerticalAngle(verticalAngle));
            isInitialized = true;
        }

        private void AdvanceSmoothing(Vector3 targetPivot, float deltaTime) {
            var targetArmLength = ClampArmLength(armLength);
            var targetVerticalAngle = ClampVerticalAngle(verticalAngle);
            if (followSmoothTime <= 0f) {
                SnapState(targetPivot, targetArmLength, targetVerticalAngle);
                return;
            }

            currentPivot = Vector3.SmoothDamp(currentPivot, targetPivot, ref pivotVelocity, followSmoothTime, Mathf.Infinity, deltaTime);
            currentArmLength = Mathf.SmoothDamp(currentArmLength, targetArmLength, ref armLengthVelocity, followSmoothTime, Mathf.Infinity, deltaTime);
            currentHorizontalAngle = Mathf.SmoothDampAngle(currentHorizontalAngle, horizontalAngle, ref horizontalVelocity, followSmoothTime, Mathf.Infinity, deltaTime);
            currentVerticalAngle = Mathf.SmoothDamp(currentVerticalAngle, targetVerticalAngle, ref verticalVelocity, followSmoothTime, Mathf.Infinity, deltaTime);
        }

        private void SnapState(Vector3 targetPivot, float targetArmLength, float targetVerticalAngle) {
            currentPivot = targetPivot;
            currentArmLength = targetArmLength;
            currentHorizontalAngle = horizontalAngle;
            currentVerticalAngle = targetVerticalAngle;
            pivotVelocity = Vector3.zero;
            armLengthVelocity = 0f;
            horizontalVelocity = 0f;
            verticalVelocity = 0f;
        }
        #endregion

        #region Auxiliar functions
        private static float ClampArmLength(float length) {
            return Mathf.Max(length, 0f);
        }

        private static float ClampVerticalAngle(float angle) {
            return Mathf.Clamp(angle, MIN_VERTICAL_ANGLE, MAX_VERTICAL_ANGLE);
        }
        #endregion
    }
}
