using UnityEngine;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Components {
    /// <summary>
    /// Interprets a downward ground sweep hit and classifies it by the real vertical gap between the collider's
    /// lowest point and the hit point: firm (tight) contact for physics, and the looser near-ground state used while
    /// the resolver steps the character up over stairs. A surface counts as ground only when its slope does not exceed
    /// the maximum walkable angle.
    /// </summary>
    public class GroundCheck {
        // Private variables
        private readonly Collider collider;
        private readonly float maxSlopeAngle;
        private readonly float groundDistance;
        private readonly float nearGroundDistance;

        /// <summary>Initializes a new instance of the <see cref="GroundCheck"/> class.</summary>
        /// <param name="collider">Collider whose lowest point measures the vertical gap to the ground.</param>
        /// <param name="maxSlopeAngle">Maximum surface angle in degrees still treated as walkable ground.</param>
        /// <param name="groundDistance">Maximum vertical gap below the feet counted as firm (tight) contact.</param>
        /// <param name="nearGroundDistance">Maximum vertical gap below the feet counted as near ground (e.g. while being stepped up over stairs).</param>
        public GroundCheck(Collider collider, float maxSlopeAngle, float groundDistance, float nearGroundDistance) {
            this.collider = collider;
            this.maxSlopeAngle = maxSlopeAngle;
            this.groundDistance = groundDistance;
            this.nearGroundDistance = nearGroundDistance;
        }

        #region Public calls
        /// <summary>Reports firm (tight) contact: walkable ground whose vertical gap below the feet is within the ground distance. Use it for physics (gravity).</summary>
        /// <param name="hit">Downward ground sweep result, or <c>null</c> when no ground was found.</param>
        /// <param name="groundNormal">Outputs the hit surface normal, or <see cref="Vector3.up"/> when no ground is found.</param>
        /// <param name="groundAngle">Outputs the slope angle in degrees between the ground normal and up, or zero when no ground is found.</param>
        /// <returns>True when the character rests on walkable ground within the tight ground distance.</returns>
        public bool CheckIsGround(RaycastHit? hit, out Vector3 groundNormal, out float groundAngle) {
            if (IsWalkable(hit, out groundNormal, out groundAngle))
                return VerticalGap(hit.Value) <= groundDistance;

            return false;
        }

        /// <summary>Reports near ground: any ground whose vertical gap below the feet is within the near-ground distance (slope is not required to be walkable). Looser than <see cref="CheckIsGround"/> so it stays set while the resolver steps the character up over stairs. Use it for state/animation, never for physics.</summary>
        /// <param name="hit">Downward ground sweep result, or <c>null</c> when no ground was found.</param>
        /// <returns>True when ground lies within the near-ground distance below the feet.</returns>
        public bool CheckIsNearGround(RaycastHit? hit) {
            // Slope is intentionally ignored here: while the resolver steps the character up a stair the downward sweep can
            // land on the step edge (a steep normal), but any solid ground within the near distance still means the character
            // is not airborne. Walkability only gates the tight CheckIsGround used by physics.
            return hit.HasValue && VerticalGap(hit.Value) <= nearGroundDistance;
        }
        #endregion

        #region Private methods
        private bool IsWalkable(RaycastHit? hit, out Vector3 groundNormal, out float groundAngle) {
            if (hit.HasValue) {
                groundNormal = hit.Value.normal;
                groundAngle = Vector3.Angle(groundNormal, Vector3.up);
                return groundAngle <= maxSlopeAngle;
            }

            groundNormal = Vector3.up;
            groundAngle = 0f;
            return false;
        }

        private float VerticalGap(RaycastHit hit) {
            return GetLowestPoint() - hit.point.y;
        }

        // The bounds of a collider only follow its transform at each physics step, so between steps they would be late.
        private float GetLowestPoint() {
            var position = collider.transform.position.y;
            var scale = collider.transform.lossyScale;
            return collider switch {
                CapsuleCollider capsule => position + capsule.center.y * scale.y - Mathf.Max(capsule.height * 0.5f * scale.y, capsule.radius * Mathf.Max(scale.x, scale.z)),
                SphereCollider sphere => position + sphere.center.y - sphere.radius,
                BoxCollider box => position + box.center.y - box.size.y * 0.5f * scale.y,
                _ => collider.bounds.min.y,
            };
        }
        #endregion
    }
}
