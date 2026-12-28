using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Continuously follows the target position with smoothing, keeping a configurable world-space offset.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Targeted/FollowTarget")]
    public sealed class FollowTarget : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform target;
        [SerializeField]
        private Vector3 offset;
        [SerializeField]
        private float smoothTime;

        // Private variables
        private Vector3 currentVelocity;

        #region Unity methods
        private void Awake() {
            if (target == null) {
                Debug.LogError("Target is not assigned.");
                return;
            }
        }

        private void LateUpdate() {
            if (target != null)
                transform.position = Vector3.SmoothDamp(transform.position, target.position + offset, ref currentVelocity, smoothTime);
        }
        #endregion
    }
}
