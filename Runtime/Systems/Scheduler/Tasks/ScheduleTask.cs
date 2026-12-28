using System;

namespace WealksPlayground.Systems.Scheduler.Runtime.Tasks {
    /// <summary>
    /// Internal timer instance managed by the Scheduler. Accumulates elapsed time until it reaches its
    /// duration, at which point it is considered completed and its callback is invoked.
    /// </summary>
    internal class ScheduleTask {
        // Public properties
        /// <summary>Unique identifier used to register and look up this task.</summary>
        public string Key => key;

        /// <summary>True when the task is paused and will skip Update accumulation.</summary>
        public bool IsPaused => isPaused;

        /// <summary>True when the accumulated time has reached or exceeded the duration.</summary>
        public bool IsCompleted => elapsedTime >= duration;

        /// <summary>Action invoked once when the task completes.</summary>
        public Action Callback => callback;

        // Private variables
        private readonly string key;
        private readonly float duration;
        private readonly Action callback;
        private float elapsedTime;
        private bool isPaused;

        /// <summary>Initializes a new instance of the <see cref="ScheduleTask"/> class.</summary>
        /// <param name="key">Unique identifier for this task.</param>
        /// <param name="duration">Total time in seconds before the task completes.</param>
        /// <param name="callback">Action invoked once when the task completes.</param>
        public ScheduleTask(string key, float duration, Action callback) {
            this.key = key;
            this.duration = duration;
            this.callback = callback;
            elapsedTime = 0f;
            isPaused = false;
        }

        #region Public calls
        /// <summary>Advances the task by one step, accumulating delta time while not paused or completed.</summary>
        /// <param name="deltaTime">Delta time in seconds for this step.</param>
        public void Update(float deltaTime) {
            if (!IsPaused && !IsCompleted)
                elapsedTime += deltaTime;
        }

        /// <summary>Suspends time accumulation without removing the task.</summary>
        public void Pause() {
            isPaused = true;
        }

        /// <summary>Resumes time accumulation after a Pause call.</summary>
        public void Resume() {
            isPaused = false;
        }
        #endregion
    }
}
