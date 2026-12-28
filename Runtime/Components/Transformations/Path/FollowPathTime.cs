using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Travels along the path over a fixed duration, so the whole route is completed in the configured time
    /// regardless of its length.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Path/FollowPathTime")]
    public sealed class FollowPathTime : FollowPathBase {
        // Editor variables
        [SerializeField]
        private float duration;

        #region Protected methods
        protected override float GetProgressDelta() {
            if (duration <= 0f) return 0f;
            return Time.deltaTime / duration;
        }

        protected override bool HasValidConfiguration() {
            if (duration <= 0) {
                Debug.LogError("Duration must be greater than zero.");
                return false;
            }

            return base.HasValidConfiguration();
        }
        #endregion
    }
}
