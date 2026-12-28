using WealksPlayground.Components.Transformations.Runtime.Enums;
using System;
using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Base <see cref="MonoBehaviour"/> for iterative transformations that interpolate from a captured origin
    /// towards a target over a fixed <c>duration</c>. Repetition is governed by <see cref="RepeatModeType"/>
    /// and progress can be shaped through an optional <see cref="AnimationCurve"/>.
    /// </summary>
    public abstract class TargetedTransformTime : MonoBehaviour {
        /// <summary>Raised on each arrival: once in single mode, in every cycle of a loop, and at both ends of a ping-pong.</summary>
        public event Action Completed;

        // Editor variables
        [SerializeField]
        private Transform target;
        [SerializeField]
        private RepeatModeType repeatMode;
        [SerializeField]
        private float duration;
        [SerializeField]
        private bool useCurve;
        [SerializeField]
        private AnimationCurve curve;

        // Private variables
        private bool isInitialized;
        private bool reversing;
        private float elapsedTime;

        /// <summary>The transform the transformation is directed towards.</summary>
        protected Transform Target => target;

        #region Unity methods
        protected virtual void Awake() {
            if (target == null) {
                Debug.LogError("Target is not assigned.");
                return;
            }

            if (duration <= 0) {
                Debug.LogError("Duration must be greater than zero.");
                return;
            }

            if (repeatMode == RepeatModeType.None) {
                Debug.LogError("Repeat mode is set to None. The transformation will not execute.");
                return;
            }

            CaptureOrigin();
            isInitialized = true;
            reversing = false;
            elapsedTime = 0;
        }

        private void Update() {
            if (isInitialized && elapsedTime < duration) {
                elapsedTime += Time.deltaTime;

                var t = Mathf.Clamp01(elapsedTime / duration);
                var eval = useCurve ? curve.Evaluate(t) : t;
                var progress = reversing ? 1f - eval : eval;
                ApplyTransformation(progress);

                if (elapsedTime >= duration)
                    HandleArrival();
            }
        }
        #endregion

        #region Protected methods
        /// <summary>Captures the origin value from which the interpolation starts.</summary>
        protected abstract void CaptureOrigin();

        /// <summary>
        /// Applies the interpolation between the captured origin and the target.
        /// </summary>
        /// <param name="t">Normalized progress in the <c>[0, 1]</c> range.</param>
        protected abstract void ApplyTransformation(float t);

        /// <summary>Snaps the transform back to the captured origin.</summary>
        protected abstract void SnapToOrigin();
        #endregion

        #region Private methods
        private void HandleArrival() {
            switch (repeatMode) {
                case RepeatModeType.Single:
                    enabled = false;
                    break;
                case RepeatModeType.Loop:
                    elapsedTime = 0f;
                    SnapToOrigin();
                    break;
                case RepeatModeType.PingPong:
                    reversing = !reversing;
                    elapsedTime = 0f;
                    break;
            }

            Completed?.Invoke();
        }
        #endregion
    }
}
