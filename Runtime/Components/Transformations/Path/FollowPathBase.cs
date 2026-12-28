using WealksPlayground.Components.Transformations.Runtime.Enums;
using System;
using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Base <see cref="MonoBehaviour"/> for followers that travel along a <see cref="Path"/> by advancing an
    /// arc-length parameter every frame. Repetition is governed by <see cref="RepeatModeType"/>, waypoint
    /// crossings raise <see cref="WaypointReached"/>, and a finished pass raises <see cref="PathCompleted"/>.
    /// Closed paths (see <see cref="Path.IsClosed"/>) are fully supported: <see cref="RepeatModeType.Loop"/>
    /// produces a seamless loop and <see cref="RepeatModeType.PingPong"/> traverses the closed route forward
    /// then retraces it in reverse.
    /// </summary>
    public abstract class FollowPathBase : MonoBehaviour {
        /// <summary>Raised with the waypoint index each time a waypoint is crossed in the travel direction.</summary>
        public event Action<int> WaypointReached;

        /// <summary>Raised when the follower reaches the end of the path in a forward pass; the return of a ping-pong does not raise it.</summary>
        public event Action PathCompleted;

        // Editor variables
        [SerializeField]
        private Path path;
        [SerializeField]
        private RepeatModeType repeatMode;
        [SerializeField]
        private bool orientToPath;
        [SerializeField]
        private float rotationSpeed;

        // Private variables
        private Path activePath;
        private float progress;
        private bool reversing;
        private bool isInitialized;
        private bool isFinished;

        /// <summary>The path the follower is currently traversing.</summary>
        protected Path ActivePath => activePath;

        #region Unity methods
        protected virtual void Awake() {
            if (!HasValidConfiguration()) return;

            if (path == null) {
                Debug.LogError("Path is not assigned.");
                return;
            }

            if (path.WaypointCount < 2) {
                Debug.LogError("Path must have at least two points.");
                return;
            }

            activePath = path;
            progress = 0f;
            reversing = false;
            isInitialized = true;
        }

        private void Update() {
            if (isInitialized) {
                var previousProgress = progress;
                var delta = GetProgressDelta();
                progress += reversing ? -delta : delta;

                DetectWaypointCrossings(previousProgress, progress);
                ApplyPosition();
                HandleBoundaries();
            }
        }
        #endregion

        #region Public calls
        /// <summary>
        /// Overrides the path traversed at runtime without modifying the path assigned in the Inspector, and
        /// restarts the traversal from the beginning. Re-enables the component when it had finished in
        /// <see cref="RepeatModeType.Single"/> mode; one disabled by other code stays disabled.
        /// </summary>
        /// <param name="newPath">The path to follow from now on. Rejected with an error when it is <c>null</c> or has fewer than two waypoints.</param>
        /// <returns><c>true</c> if the path was accepted; otherwise, <c>false</c>, also when the Inspector settings of the follower are not valid.</returns>
        public bool TrySetTargetPath(Path newPath) {
            if (!HasValidConfiguration()) return false;

            if (newPath == null) {
                Debug.LogError("Target path is null.");
                return false;
            }

            if (newPath.WaypointCount < 2) {
                Debug.LogError("Target path must have at least two points.");
                return false;
            }

            activePath = newPath;
            progress = 0f;
            reversing = false;
            isInitialized = true;
            if (isFinished) {
                isFinished = false;
                enabled = true;
            }

            return true;
        }
        #endregion

        #region Protected methods
        /// <summary>Amount the arc-length parameter advances this frame, in the <c>[0, 1]</c> space.</summary>
        /// <returns>The normalized progress increment for the current frame.</returns>
        protected abstract float GetProgressDelta();

        /// <summary>Checks the Inspector settings that the follower needs to move, and logs an error for the first invalid one.</summary>
        /// <returns><c>true</c> if the follower can move along a path; otherwise, <c>false</c>.</returns>
        protected virtual bool HasValidConfiguration() {
            if (repeatMode == RepeatModeType.None) {
                Debug.LogError("Repeat mode is set to None, so the follower will not move.");
                return false;
            }

            if (orientToPath && rotationSpeed <= 0f) {
                Debug.LogError("Rotation speed must be greater than zero when orienting to path.");
                return false;
            }

            return true;
        }
        #endregion

        #region Private methods
        private void ApplyPosition() {
            var position = activePath.EvaluatePosition(Mathf.Clamp01(progress));

            if (orientToPath) {
                var direction = position - transform.position;
                if (direction.sqrMagnitude > Mathf.Epsilon) {
                    var targetRotation = Quaternion.LookRotation(direction);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
                }
            }

            transform.position = position;
        }

        private void DetectWaypointCrossings(float from, float to) {
            if (!Mathf.Approximately(from, to)) {
                var count = activePath.WaypointCount;
                if (to > from) {
                    for (var i = 0; i < count; i++) {
                        var waypointProgress = activePath.GetWaypointProgress(i);
                        if (waypointProgress > from && waypointProgress <= to)
                            WaypointReached?.Invoke(i);
                    }
                } else {
                    for (var i = count - 1; i >= 0; i--) {
                        var waypointProgress = activePath.GetWaypointProgress(i);
                        if (waypointProgress < from && waypointProgress >= to)
                            WaypointReached?.Invoke(i);
                    }
                }
            }
        }

        private void HandleBoundaries() {
            if (!reversing && progress >= 1f) {
                switch (repeatMode) {
                    case RepeatModeType.Single:
                        progress = 1f;
                        isFinished = true;
                        enabled = false;
                        break;
                    case RepeatModeType.Loop:
                        progress = 0f;
                        break;
                    case RepeatModeType.PingPong:
                        progress = 1f;
                        reversing = true;
                        break;
                }

                PathCompleted?.Invoke();
            } else if (reversing && progress <= 0f) {
                progress = 0f;
                reversing = false;
            }
        }
        #endregion
    }
}
