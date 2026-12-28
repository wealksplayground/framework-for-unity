using UnityEngine;

namespace WealksPlayground.Components.Cameras.Runtime {
    /// <summary>
    /// Keeps an arm-mounted camera from clipping scene geometry between its pivot and the desired position. A
    /// <see cref="Physics.SphereCast"/> sweep along the arm detects blocking colliders and pulls the camera in to the
    /// last clear spot; once the obstruction clears, the camera eases back out to its full reach. The effective
    /// distance is the only state this helper owns, so it must live for the lifetime of the camera that uses it.
    /// </summary>
    /// <remarks>
    /// The sweep uses <see cref="Physics.SphereCastNonAlloc"/> into a reusable buffer to avoid per-frame garbage.
    /// The non-alloc form also lets the resolver scan
    /// every hit and skip the ones belonging to the ignored target, selecting the closest remaining blocker. Both the
    /// retraction and the recovery are smoothed with independent times, so a smoothing time of 0 in either
    /// direction collapses to an instant change for that direction only; note that a retraction time greater than 0 can
    /// leave the camera briefly behind the obstacle before it catches up. The configured desired position is never
    /// mutated.
    /// </remarks>
    public class CameraCollision {
        // Constants
        private const int MAX_HITS = 8;

        // Private variables
        private readonly RaycastHit[] hitBuffer = new RaycastHit[MAX_HITS];
        private float currentDistance;
        private float distanceVelocity;
        private bool isInitialized;

        /// <summary>Initializes a new instance of the <see cref="CameraCollision"/> class with a cleared smoothing state.</summary>
        public CameraCollision() {
            Reset();
        }

        #region Public methods
        /// <summary>
        /// Clears the smoothed distance so the next <see cref="Resolve"/> snaps to the computed distance instead of
        /// easing from a stale value. Call when re-seeding the camera, for example after a target change or a teleport.
        /// </summary>
        public void Reset() {
            currentDistance = 0f;
            distanceVelocity = 0f;
            isInitialized = false;
        }

        /// <summary>
        /// Resolves a collision-safe camera position along the pivot-to-desired arm. Sweeps a sphere of
        /// <paramref name="radius"/> toward the desired position; if it hits a non-ignored collider, the camera is
        /// placed <paramref name="safetyMargin"/> short of the impact, otherwise it reaches the full distance. The
        /// effective distance retracts over <paramref name="retractionSmoothTime"/> and recovers over
        /// <paramref name="recoverySmoothTime"/>, each eased independently.
        /// </summary>
        /// <param name="pivot">World-space point the arm pivots around (never obstructed).</param>
        /// <param name="desiredPosition">Unobstructed camera position requested by the arm; left unmodified.</param>
        /// <param name="radius">Sphere radius of the sweep, matching the camera's near clearance.</param>
        /// <param name="safetyMargin">Gap kept between the camera and the blocking surface, in world units.</param>
        /// <param name="retractionSmoothTime">SmoothDamp time for easing inward toward an obstacle; 0 snaps instantly.</param>
        /// <param name="recoverySmoothTime">SmoothDamp time for easing back out; 0 snaps instantly.</param>
        /// <param name="blockingMask">Layers treated as camera obstructions.</param>
        /// <param name="ignoredTarget">Transform whose hierarchy is excluded from the sweep, typically the subject.</param>
        /// <param name="deltaTime">Frame delta time in seconds; drives framerate-independent smoothing.</param>
        /// <returns>A collision-safe world-space position between the pivot and the desired position.</returns>
        public Vector3 Resolve(Vector3 pivot, Vector3 desiredPosition, float radius, float safetyMargin, float retractionSmoothTime, float recoverySmoothTime, LayerMask blockingMask, Transform ignoredTarget, float deltaTime) {
            var offset = desiredPosition - pivot;
            var fullDistance = offset.magnitude;
            if (fullDistance < Mathf.Epsilon) return pivot;

            var direction = offset / fullDistance;
            var targetDistance = ResolveTargetDistance(pivot, direction, radius, fullDistance, safetyMargin, blockingMask, ignoredTarget);

            if (!isInitialized) {
                currentDistance = targetDistance;
                isInitialized = true;
            }

            currentDistance = SmoothDistance(targetDistance, retractionSmoothTime, recoverySmoothTime, deltaTime);
            currentDistance = Mathf.Clamp(currentDistance, 0f, fullDistance);
            return pivot + direction * currentDistance;
        }
        #endregion

        #region Private methods
        private float ResolveTargetDistance(Vector3 pivot, Vector3 direction, float radius, float fullDistance, float safetyMargin, LayerMask blockingMask, Transform ignoredTarget) {
            var hitCount = Physics.SphereCastNonAlloc(pivot, radius, direction, hitBuffer, fullDistance, blockingMask, QueryTriggerInteraction.Ignore);
            var closestDistance = fullDistance;
            for (int i = 0; i < hitCount; i++) {
                var hit = hitBuffer[i];
                if (IsIgnored(hit.collider, ignoredTarget)) continue;
                if (hit.distance < closestDistance) closestDistance = hit.distance;
            }

            if (closestDistance < fullDistance) return Mathf.Max(closestDistance - safetyMargin, 0f);
            return fullDistance;
        }

        private float SmoothDistance(float targetDistance, float retractionSmoothTime, float recoverySmoothTime, float deltaTime) {
            // Pick the smoothing time by direction; SmoothDamp handles the velocity sign change across reversals.
            var isRetracting = targetDistance < currentDistance;
            var smoothTime = isRetracting ? retractionSmoothTime : recoverySmoothTime;
            if (smoothTime <= 0f) {
                distanceVelocity = 0f;
                return targetDistance;
            }

            return Mathf.SmoothDamp(currentDistance, targetDistance, ref distanceVelocity, smoothTime, Mathf.Infinity, deltaTime);
        }
        #endregion

        #region Auxiliar functions
        private static bool IsIgnored(Collider hitCollider, Transform ignoredTarget) {
            if (ignoredTarget != null) {
                var hitTransform = hitCollider.transform;
                return hitTransform == ignoredTarget || hitTransform.IsChildOf(ignoredTarget);
            }

            return false;
        }
        #endregion
    }
}
