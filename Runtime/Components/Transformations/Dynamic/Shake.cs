using WealksPlayground.Components.Transformations.Runtime.Enums;
using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Softly wanders the transform around its original local position by picking random nearby target points
    /// and moving smoothly towards them. The effect is driven by the component's enabled state: it starts on
    /// enable and restores the original local position on disable.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Dynamic/Shake")]
    public sealed class Shake : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private float intensity;
        [SerializeField]
        private float speed;
        [SerializeField]
        private AxisType frozenAxis;

        // Private variables
        private Vector3 originalPosition;
        private Vector3 targetPosition;

        #region Unity methods
        private void Awake() {
            originalPosition = transform.localPosition;
        }

        private void OnEnable() {
            originalPosition = transform.localPosition;
            targetPosition = PickTargetPosition();
        }

        private void Update() {
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, targetPosition, speed * Time.deltaTime);

            if ((transform.localPosition - targetPosition).sqrMagnitude <= Mathf.Epsilon) {
                targetPosition = PickTargetPosition();
            }
        }

        private void OnDisable() {
            transform.localPosition = originalPosition;
        }
        #endregion

        #region Auxiliar functions
        private Vector3 PickTargetPosition() {
            var offset = Random.insideUnitSphere * intensity;

            if ((frozenAxis & AxisType.X) != 0) offset.x = 0f;
            if ((frozenAxis & AxisType.Y) != 0) offset.y = 0f;
            if ((frozenAxis & AxisType.Z) != 0) offset.z = 0f;

            return originalPosition + offset;
        }
        #endregion
    }
}
