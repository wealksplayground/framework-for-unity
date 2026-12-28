using UnityEngine;

namespace WealksPlayground.Components.Cameras.Runtime {
    /// <summary>
    /// Pure geometry helper for an orbital camera arm: given a pivot, a yaw and pitch, and an arm length, it computes
    /// the desired camera position and orientation. The distance from the pivot to the computed position always equals
    /// the configured length, so changing the angles rotates the arm without altering its reach. Stateless and
    /// side-effect-free, so every arm-based camera can reuse it.
    /// </summary>
    public static class CameraArm {
        #region Public methods
        /// <summary>
        /// Computes the desired camera position at the end of an arm of <paramref name="armLength"/>, swung around the
        /// pivot by the given yaw and pitch. The result always sits exactly <paramref name="armLength"/> from the pivot.
        /// </summary>
        /// <param name="pivot">World-space reference point the arm rotates around.</param>
        /// <param name="horizontalAngle">Yaw in degrees around the vertical axis.</param>
        /// <param name="verticalAngle">Pitch in degrees around the horizontal axis.</param>
        /// <param name="armLength">Distance from the pivot to the camera, in world units.</param>
        /// <returns>The world-space camera position at the end of the arm.</returns>
        public static Vector3 CalculatePosition(Vector3 pivot, float horizontalAngle, float verticalAngle, float armLength) {
            var orientation = Quaternion.Euler(verticalAngle, horizontalAngle, 0f);
            return pivot + (orientation * Vector3.back) * armLength;
        }

        /// <summary>Computes the arm orientation for the given yaw and pitch, pointing the camera's forward axis toward the pivot.</summary>
        /// <param name="horizontalAngle">Yaw in degrees around the vertical axis.</param>
        /// <param name="verticalAngle">Pitch in degrees around the horizontal axis.</param>
        /// <returns>The rotation that orients the camera along the arm.</returns>
        public static Quaternion CalculateRotation(float horizontalAngle, float verticalAngle) {
            return Quaternion.Euler(verticalAngle, horizontalAngle, 0f);
        }

        /// <summary>
        /// Builds a rotation that looks from <paramref name="from"/> toward <paramref name="focus"/>. A near-zero
        /// direction is degenerate and cannot define an orientation, so the identity rotation is returned instead.
        /// </summary>
        /// <param name="from">World-space position the look direction starts at.</param>
        /// <param name="focus">World-space point to look toward.</param>
        /// <returns>The look-at rotation, or <see cref="Quaternion.identity"/> when the points nearly coincide.</returns>
        public static Quaternion LookAtRotation(Vector3 from, Vector3 focus) {
            return LookAtRotation(from, focus, Quaternion.identity);
        }

        /// <summary>
        /// Builds a rotation that looks from <paramref name="from"/> toward <paramref name="focus"/>, or returns
        /// <paramref name="fallback"/> when they nearly coincide. A camera that reaches its pivot keeps the arm
        /// orientation this way.
        /// </summary>
        /// <param name="from">World-space position the look direction starts at.</param>
        /// <param name="focus">World-space point to look toward.</param>
        /// <param name="fallback">Rotation to use when the points nearly coincide.</param>
        /// <returns>The look-at rotation, or <paramref name="fallback"/> when the points nearly coincide.</returns>
        public static Quaternion LookAtRotation(Vector3 from, Vector3 focus, Quaternion fallback) {
            // The normalized direction is zero when the points are too close to define one.
            var direction = (focus - from).normalized;
            return direction == Vector3.zero ? fallback : Quaternion.LookRotation(direction);
        }
        #endregion
    }
}
