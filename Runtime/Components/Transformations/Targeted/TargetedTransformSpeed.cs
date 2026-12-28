using WealksPlayground.Components.Transformations.Runtime.Enums;
using System;
using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Base <see cref="MonoBehaviour"/> for iterative transformations that move from a captured origin towards a
    /// target at a constant <c>speed</c>. Repetition is governed by <see cref="RepeatModeType"/> and arrival is
    /// detected once the remaining distance falls within <c>threshold</c>.
    /// </summary>
    public abstract class TargetedTransformSpeed : MonoBehaviour {
        /// <summary>Raised on each arrival: once in single mode, in every cycle of a loop, and at both ends of a ping-pong.</summary>
        public event Action Completed;

        // Editor variables
        [SerializeField]
        private Transform target;
        [SerializeField]
        private RepeatModeType repeatMode;
        [SerializeField]
        private float speed;
        [SerializeField]
        private float threshold;

        // Private variables
        private bool isInitialized;
        private bool reversing;

        /// <summary>The transform the transformation is directed towards.</summary>
        protected Transform Target => target;

        /// <summary>Distance tolerance used to consider the target reached.</summary>
        protected float Threshold => threshold;

        #region Unity methods
        protected virtual void Awake() {
            if (target == null) {
                Debug.LogError("Target is not assigned.");
                return;
            }

            if (speed <= 0) {
                Debug.LogError("Speed must be greater than zero.");
                return;
            }

            if (repeatMode == RepeatModeType.None) {
                Debug.LogError("Repeat mode is set to None. The transformation will not execute.");
                return;
            }

            CaptureOrigin();
            isInitialized = true;
            reversing = false;
        }


        private void Update() {
            if (isInitialized) {
                var maxDelta = speed * Time.deltaTime;
                var arrived = MoveStep(reversing, maxDelta);

                if (arrived)
                    HandleArrival();
            }
        }
        #endregion

        #region Protected methods
        /// <summary>Captures the origin value from which the movement starts.</summary>
        protected abstract void CaptureOrigin();

        /// <summary>
        /// Moves a single step towards the destination.
        /// </summary>
        /// <param name="towardOrigin">When <c>true</c> the step moves back towards the captured origin.</param>
        /// <param name="maxDelta">Maximum displacement allowed for this step.</param>
        /// <returns><c>true</c> if the destination was reached within <see cref="Threshold"/>.</returns>
        protected abstract bool MoveStep(bool towardOrigin, float maxDelta);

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
                    SnapToOrigin();
                    break;
                case RepeatModeType.PingPong:
                    reversing = !reversing;
                    break;
            }

            Completed?.Invoke();
        }
        #endregion
    }
}
