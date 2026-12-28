using UnityEngine;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Components {
    /// <summary>
    /// Interprets an overhead cast result to report whether the character's head is blocked by a near-flat ceiling.
    /// Only a ceiling whose slope stays within the maximum angle counts as a block, cutting off the jump; a more
    /// steeply sloped ceiling does not block, letting the jump continue while the collide-and-slide resolver slides
    /// the motion along it.
    /// </summary>
    public class HeadCheck {
        // Private variables
        private readonly float maxSlopeAngle;

        /// <summary>Initializes a new instance of the <see cref="HeadCheck"/> class.</summary>
        /// <param name="maxSlopeAngle">Maximum ceiling slope in degrees that still blocks a jump.</param>
        public HeadCheck(float maxSlopeAngle) {
            this.maxSlopeAngle = maxSlopeAngle;
        }

        #region Public calls
        /// <summary>Reports whether the given overhead cast found a near-flat ceiling that blocks upward movement.</summary>
        /// <param name="hit">Overhead cast result, or <c>null</c> when nothing is above.</param>
        /// <returns>True when the ceiling slope is at or below the maximum angle and blocks upward movement.</returns>
        public bool CheckIsBlocked(RaycastHit? hit) {
            if (hit.HasValue) {
                var ceilingAngle = Vector3.Angle(hit.Value.normal, Vector3.down);
                return ceilingAngle <= maxSlopeAngle;
            }

            return false;
        }
        #endregion
    }
}
