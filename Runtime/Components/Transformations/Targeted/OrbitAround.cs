using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Continuously orbits the transform around the target at a constant radius and angular speed, revolving
    /// about the configured direction axis and always tracking the target's current position.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/OrbitAround")]
    public sealed class OrbitAround : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform target;
        [SerializeField]
        private Vector3 direction;
        [SerializeField]
        private float radius;
        [SerializeField]
        private float angularSpeed;
        [SerializeField]
        private bool lookAtTarget;

        // Private variables
        private Vector3 normalizedAxis;
        private Vector3 radialAxis;
        private Vector3 tangentAxis;
        private float currentAngle;

        #region Unity methods
        private void Awake() {
            if (target == null) {
                Debug.LogError("Target is not assigned.");
                return;
            }

            InitializeOrbitBasis();
        }

        private void Update() {
            if (target == null) return;

            currentAngle += angularSpeed * Time.deltaTime;
            var angleRadians = currentAngle * Mathf.Deg2Rad;
            var orbitOffset = (radialAxis * Mathf.Cos(angleRadians) + tangentAxis * Mathf.Sin(angleRadians)) * radius;

            transform.position = target.position + orbitOffset;
            if (lookAtTarget) transform.LookAt(target);
        }
        #endregion

        #region Private methods
        private void InitializeOrbitBasis() {
            normalizedAxis = direction.normalized;
            if (normalizedAxis.sqrMagnitude < Mathf.Epsilon) normalizedAxis = Vector3.up;

            // Seed the orbit plane from the current offset so the object starts orbiting from where it already is.
            var currentOffset = transform.position - target.position;
            radialAxis = Vector3.ProjectOnPlane(currentOffset, normalizedAxis);
            if (radialAxis.sqrMagnitude < Mathf.Epsilon) radialAxis = BuildPerpendicular(normalizedAxis);

            radialAxis.Normalize();
            tangentAxis = Vector3.Cross(normalizedAxis, radialAxis).normalized;
        }
        #endregion

        #region Auxiliar functions
        private static Vector3 BuildPerpendicular(Vector3 axis) {
            var reference = Mathf.Abs(axis.y) < 1f ? Vector3.up : Vector3.right;
            return Vector3.Cross(axis, reference).normalized;
        }
        #endregion
    }
}
