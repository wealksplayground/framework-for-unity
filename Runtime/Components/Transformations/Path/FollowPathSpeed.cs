using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Travels along the path at a constant linear speed, so the arrival time depends on the path length.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Path/FollowPathSpeed")]
    public sealed class FollowPathSpeed : FollowPathBase {
        // Editor variables
        [SerializeField]
        private float speed;

        #region Protected methods
        protected override float GetProgressDelta() {
            if (ActivePath.TotalLength <= 0f) return 0f;
            return (speed * Time.deltaTime) / ActivePath.TotalLength;
        }

        protected override bool HasValidConfiguration() {
            if (speed <= 0) {
                Debug.LogError("Speed must be greater than zero.");
                return false;
            }

            return base.HasValidConfiguration();
        }
        #endregion
    }
}
