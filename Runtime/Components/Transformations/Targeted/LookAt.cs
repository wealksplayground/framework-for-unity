using WealksPlayground.Components.Transformations.Runtime.Enums;
using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Continuously rotates the transform towards the target at a constant angular speed, except on the axes
    /// frozen via <see cref="AxisType"/>.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/LookAt")]
    public sealed class LookAt : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform target;
        [SerializeField]
        private AxisType freezeAxis;
        [SerializeField]
        private float rotationSpeed;

        #region Unity methods
        private void Awake() {
            if (target == null) {
                Debug.LogError("Target is not assigned.");
                return;
            }

            if (rotationSpeed <= 0f) {
                Debug.LogError("Rotation speed must be greater than zero.");
                return;
            }

            if (freezeAxis == AxisType.All) {
                Debug.LogError("All axes are frozen. At least one axis must be free for rotation.");
                return;
            }
        }

        private void Update() {
            if (target != null && freezeAxis != AxisType.All) {
                var direction = target.position - transform.position;
                if (direction.sqrMagnitude > Mathf.Epsilon) {
                    var currentEuler = transform.rotation.eulerAngles;
                    var targetEuler = Quaternion.LookRotation(direction).eulerAngles;
                    var targetRotation = Quaternion.Euler(
                        (freezeAxis & AxisType.X) != 0 ? currentEuler.x : targetEuler.x,
                        (freezeAxis & AxisType.Y) != 0 ? currentEuler.y : targetEuler.y,
                        (freezeAxis & AxisType.Z) != 0 ? currentEuler.z : targetEuler.z);

                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                }
            }
        }
        #endregion
    }
}
