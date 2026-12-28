using UnityEngine;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Components {
    /// <summary>
    /// Resolves a desired displacement against the world using an iterative collide-and-slide sweep. Each iteration
    /// casts the collider along the remaining motion, advances up to the contact (minus a skin width), classifies the
    /// hit surface as ground, wall, or ceiling via <see cref="ClassifySurface"/>, and adjusts the remaining motion
    /// accordingly (project along slopes, cancel vertical motion under ceilings, step up small ledges, or slide along walls).
    /// </summary>
    internal class KinematicCollisionResolver {
        private const float CEILING_ANGLE = 125f;
        private const float SPHERE_CAST_RADIUS = 0.02f;
        private const int MAX_ITERATIONS = 3;
        private const float MIN_STEP_DEPTH = 0.1f;

        private readonly Collider collider;
        private readonly LayerMask layerMask;
        private readonly float skinWidth;
        private readonly float maxSlopeAngle;
        private readonly float stepHeight;
        private bool canStepUp;

        /// <summary>True when the last <see cref="Resolve"/> raised the collider over a step, which holds it like the ground does.</summary>
        public bool HasSteppedUp { get; private set; }

        /// <summary>Initializes a new instance of the <see cref="KinematicCollisionResolver"/> class.</summary>
        /// <param name="collider">Collider swept against the world; determines the cast shape.</param>
        /// <param name="layerMask">Layers treated as solid during the sweep.</param>
        /// <param name="skinWidth">Contact tolerance kept between the collider and surfaces.</param>
        /// <param name="maxSlopeAngle">Maximum angle in degrees a surface can have to be classified as walkable ground.</param>
        /// <param name="stepHeight">Maximum ledge height in units the resolver can step up over.</param>
        public KinematicCollisionResolver(Collider collider, LayerMask layerMask, float skinWidth, float maxSlopeAngle, float stepHeight) {
            this.collider = collider;
            this.layerMask = layerMask;
            this.skinWidth = skinWidth;
            this.maxSlopeAngle = maxSlopeAngle;
            this.stepHeight = stepHeight;
        }

        #region Public calls
        /// <summary>
        /// Sweeps the desired displacement against the world and returns the collision-corrected end position.
        /// On walkable ground the horizontal motion is first projected onto the ground plane so the character follows
        /// slopes without losing speed.
        /// </summary>
        /// <param name="position">Current world position of the collider.</param>
        /// <param name="deltaVelocity">Desired displacement for this frame.</param>
        /// <param name="isGrounded">Whether the character rests on walkable ground. Steps are only climbed from the ground, never in the middle of a jump or a fall.</param>
        /// <param name="isNearGround">Whether there is ground within the step height below the character, as there is during a whole step.</param>
        /// <param name="groundNormal">Ground surface normal from the ground check, used to project motion on slopes.</param>
        /// <param name="groundAngle">Ground slope angle in degrees; motion is projected only when it is walkable.</param>
        /// <returns>The resolved world position after collide-and-slide.</returns>
        public Vector3 Resolve(Vector3 position, Vector3 deltaVelocity, bool isGrounded, bool isNearGround, Vector3 groundNormal, float groundAngle) {
            // A step takes several frames, and the character does not touch the ground until it is over it. After a jump or a
            // fall, the walls that it reaches are not steps until it lands.
            canStepUp = isGrounded || (canStepUp && isNearGround && deltaVelocity.y <= 0f);
            HasSteppedUp = false;

            var previousNormal = Vector3.zero;
            var remaining = deltaVelocity;
            if (groundAngle <= maxSlopeAngle)
                remaining = Vector3.ProjectOnPlane(remaining, groundNormal) + remaining.y * Vector3.up;

            for (var i = 0; i < MAX_ITERATIONS && remaining.sqrMagnitude > float.Epsilon; i++) {
                var direction = remaining.normalized;
                if (!TryGetCollision(position, direction, remaining.magnitude, out var hit)) {
                    position += remaining;
                    remaining = Vector3.zero;
                } else {
                    var moveDistance = Mathf.Max(hit.distance - skinWidth, 0f);
                    var moveStep = direction * moveDistance;
                    position += moveStep;
                    remaining -= moveStep;

                    switch (ClassifySurface(hit.normal)) {
                        case SurfaceType.Ceiling:
                            remaining.y = 0;
                            break;
                        case SurfaceType.Ground:
                            remaining = Vector3.ProjectOnPlane(remaining, hit.normal);
                            break;
                        case SurfaceType.Wall:
                            if (canStepUp && TryGetStepTop(position, hit, out var stepTop)) {
                                remaining = Vector3.up * Mathf.Min(deltaVelocity.magnitude, stepTop + skinWidth - position.y);
                                HasSteppedUp = true;
                            } else if (isGrounded && deltaVelocity.y <= 0f) {
                                // Along the foot of the wall. If it leaned back, it would lift the character, only to drop it in the next frame.
                                remaining = Vector3.Project(remaining, Vector3.Cross(groundNormal, hit.normal));
                            } else {
                                remaining = Vector3.ProjectOnPlane(remaining, hit.normal);
                            }
                            break;
                    }

                    // Two surfaces can send the motion against each other. The only way out is along the line where they meet.
                    if (Vector3.Dot(remaining, previousNormal) < 0f)
                        remaining = Vector3.Project(remaining, Vector3.Cross(previousNormal, hit.normal));
                    previousNormal = hit.normal;
                }
            }

            return position;
        }
        #endregion

        #region Private methods
        private bool TryGetCollision(Vector3 position, Vector3 direction, float distance, out RaycastHit hit) {
            switch (collider) {
                case CapsuleCollider capsule: {
                    var center = position + capsule.center;
                    var halfHeight = Mathf.Max(capsule.height * 0.5f - capsule.radius, 0f);
                    return Physics.CapsuleCast(center + Vector3.up * halfHeight, center + Vector3.down * halfHeight, capsule.radius, direction, out hit, distance + skinWidth, layerMask, QueryTriggerInteraction.Ignore);
                }
                case SphereCollider sphere: {
                    var center = position + sphere.center;
                    return Physics.SphereCast(center, sphere.radius, direction, out hit, distance + skinWidth, layerMask, QueryTriggerInteraction.Ignore);
                }
                case BoxCollider box: {
                    var center = position + box.center;
                    var halfExtents = Vector3.Scale(box.size, box.transform.lossyScale) * 0.5f;
                    return Physics.BoxCast(center, halfExtents, direction, out hit, box.transform.rotation, distance + skinWidth, layerMask, QueryTriggerInteraction.Ignore);
                }
                default: {
                    var bounds = collider.bounds;
                    return Physics.SphereCast(bounds.center, Mathf.Min(bounds.extents.x, bounds.extents.z), direction, out hit, distance + skinWidth, layerMask, QueryTriggerInteraction.Ignore);
                }
            }
        }

        // A step is a wall that the raised collider passes over, with walkable ground on top and room for the head.
        private bool TryGetStepTop(Vector3 position, RaycastHit wallHit, out float stepTop) {
            var direction = Vector3.ProjectOnPlane(-wallHit.normal, Vector3.up).normalized;
            var raisedPosition = position + Vector3.up * (stepHeight + skinWidth);
            stepTop = position.y;

            if (!TryGetCollision(raisedPosition, direction, MIN_STEP_DEPTH, out _)) {
                // The wall is at the surface of the collider and not at its center, so the top is searched right behind the contact.
                var wallDistance = Vector3.Dot(wallHit.point - position, direction);
                var origin = raisedPosition + direction * (wallDistance + SPHERE_CAST_RADIUS) + Vector3.up * SPHERE_CAST_RADIUS;
                if (Physics.SphereCast(origin, SPHERE_CAST_RADIUS, Vector3.down, out var topHit, stepHeight + skinWidth, layerMask, QueryTriggerInteraction.Ignore) && ClassifySurface(topHit.normal) == SurfaceType.Ground) {
                    stepTop = topHit.point.y;
                    return !TryGetCollision(position, Vector3.up, stepTop - position.y, out _);
                }
            }

            return false;
        }

        private SurfaceType ClassifySurface(Vector3 hitNormal) {
            var angle = Vector3.Angle(hitNormal, Vector3.up);
            if (angle <= maxSlopeAngle) return SurfaceType.Ground;
            if (angle >= CEILING_ANGLE) return SurfaceType.Ceiling;
            return SurfaceType.Wall;
        }
        #endregion

        private enum SurfaceType {
            /// <summary>Walkable surface whose angle is at or below the maximum slope.</summary>
            Ground,

            /// <summary>Steep surface between the walkable and ceiling thresholds; motion slides along it.</summary>
            Wall,

            /// <summary>Overhanging surface at or above the ceiling angle; upward motion is cancelled.</summary>
            Ceiling
        }
    }
}
