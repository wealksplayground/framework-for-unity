using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Common.Enums;
using WealksPlayground.Components.CharacterControllers.Runtime.Common.Structs;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Components {
    /// <summary>
    /// Runs the requested overhead, ground, and stand-clearance sweeps for a character collider in a single pass
    /// and returns their hits. The enabled sweeps are selected with a <see cref="PhysicsChecks"/> flag mask.
    /// </summary>
    public class PhysicsCheck {
        // Private variables
        private readonly Collider collider;
        private readonly LayerMask checkLayers;
        private readonly PhysicsChecks checks;
        private readonly float skinWidth;
        private readonly float standHeight;
        private readonly float groundProbeDistance;

        /// <summary>Initializes a new instance of the <see cref="PhysicsCheck"/> class and caches the collider's stand height.</summary>
        /// <param name="collider">Collider whose bounds define the sweep geometry.</param>
        /// <param name="checkLayers">Layers the sweeps test against.</param>
        /// <param name="checks">Flag mask selecting which sweeps to run.</param>
        /// <param name="skinWidth">Contact tolerance added to the sweep distance.</param>
        /// <param name="groundProbeDistance">Extra downward reach for the ground check so the character stays grounded while the resolver steps it up over stairs (typically the step height).</param>
        public PhysicsCheck(Collider collider, LayerMask checkLayers, PhysicsChecks checks, float skinWidth, float groundProbeDistance) {
            this.collider = collider;
            this.checkLayers = checkLayers;
            this.checks = checks;
            this.skinWidth = skinWidth;
            this.groundProbeDistance = groundProbeDistance;

            standHeight = GetOriginalHeight(collider);
        }

        #region Public calls
        /// <summary>Runs the enabled sweeps and returns their hits.</summary>
        /// <returns>The hits for each requested check; unrequested checks are <c>null</c>.</returns>
        public PhysicsCheckResult CheckHits() {
            ObtainCollidersBound(out var bottomCenter, out var topCenter, out var radius);

            RaycastHit? ground = null;
            RaycastHit? ceiling = null;
            RaycastHit? stand = null;

            if ((checks & PhysicsChecks.GroundCheck) != 0) ground = CheckGround(bottomCenter, radius);
            if ((checks & PhysicsChecks.CeilingCheck) != 0) ceiling = CheckCeiling(topCenter, radius);
            if ((checks & PhysicsChecks.StandCheck) != 0) stand = CheckStand(bottomCenter, radius);

            return new PhysicsCheckResult(ground, ceiling, stand);
        }
        #endregion

        #region Private methods
        private RaycastHit? CheckGround(Vector3 bottom, float radius) {
            var origin = bottom + Vector3.up * radius;
            return Physics.SphereCast(origin, radius, Vector3.down, out var hit, radius * 2f + skinWidth * 3f + groundProbeDistance, checkLayers, QueryTriggerInteraction.Ignore) ? hit : null;
        }

        private RaycastHit? CheckCeiling(Vector3 top, float radius) {
            return Physics.SphereCast(top, radius, Vector3.up, out var hit, radius + skinWidth * 2, checkLayers, QueryTriggerInteraction.Ignore) ? hit : null;
        }


        private RaycastHit? CheckStand(Vector3 bottom, float radius) {
            return Physics.SphereCast(bottom - Vector3.up * radius, radius, Vector3.up, out var hit, standHeight - radius * 2, checkLayers, QueryTriggerInteraction.Ignore) ? hit : null;
        }

        private void ObtainCollidersBound(out Vector3 bottomCenter, out Vector3 topCenter, out float radius) {
            switch (collider) {
                case CapsuleCollider capsule:
                    var scale = capsule.transform.lossyScale;
                    var scaledHeight = capsule.height * scale.y;
                    radius = capsule.radius * Mathf.Max(scale.x, scale.z);

                    var offset = Vector3.up * radius;
                    var position = capsule.transform.position + Vector3.Scale(capsule.center, scale);
                    var halfHeight = Vector3.up * Mathf.Max(scaledHeight * 0.5f - radius, 0f);
                    bottomCenter = position - halfHeight + offset;
                    topCenter = position + halfHeight - offset;
                    break;
                case SphereCollider sphere:
                    radius = sphere.radius;

                    offset = Vector3.up * radius;
                    position = sphere.transform.position + sphere.center;
                    bottomCenter = position + offset;
                    topCenter = position - offset;
                    break;
                case BoxCollider box:
                    radius = Mathf.Min(box.size.x * box.transform.lossyScale.x, box.size.z * box.transform.lossyScale.z) * 0.5f;

                    offset = Vector3.up * radius;
                    position = box.transform.position + box.center;
                    halfHeight = Vector3.up * (box.size.y * 0.5f * box.transform.lossyScale.y);
                    bottomCenter = position - halfHeight + offset;
                    topCenter = position + halfHeight - offset;
                    break;
                default:
                    var bounds = collider.bounds;
                    radius = Mathf.Min(bounds.extents.x, bounds.extents.z);

                    bottomCenter = new Vector3(bounds.center.x, bounds.min.y + radius, bounds.center.z);
                    topCenter = new Vector3(bounds.center.x, bounds.max.y - radius, bounds.center.z);
                    break;
            }
        }
        #endregion

        #region Auxiliar functions
        private float GetOriginalHeight(Collider collider) {
            return collider switch {
                CapsuleCollider capsule => capsule.height,
                SphereCollider sphere => sphere.radius * 2f,
                BoxCollider box => box.size.y,
                _ => collider.bounds.size.y,
            };
        }
        #endregion
    }
}
