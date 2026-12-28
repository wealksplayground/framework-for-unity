using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.Scheduler.Runtime.Tasks;

namespace WealksPlayground.Systems.Scheduler.Runtime {
    /// <summary>
    /// Manages a collection of active timer tasks, driving them from an external Update loop. Tasks are
    /// identified by a unique string key, invoke a callback on completion, and are removed automatically.
    /// </summary>
    public class Scheduler {
        // Private variables
        private readonly Dictionary<string, ScheduleTask> taskDictionary;
        private readonly List<ScheduleTask> tasks;
        private readonly List<ScheduleTask> completedTasks;

        /// <summary>Initializes a new instance of the <see cref="Scheduler"/> class.</summary>
        public Scheduler() {
            taskDictionary = new Dictionary<string, ScheduleTask>();
            tasks = new List<ScheduleTask>();
            completedTasks = new List<ScheduleTask>();
        }

        #region Public call
        /// <summary>Registers a new task with the given key, duration, and completion callback. Returns false if the key is invalid, the duration is not positive, or the key already exists.</summary>
        /// <param name="key">Unique identifier used to register and look up the task.</param>
        /// <param name="duration">Total time in seconds before the callback fires. Must be greater than zero.</param>
        /// <param name="callback">Action invoked once when the task completes.</param>
        public bool TryAddTask(string key, float duration, System.Action callback) {
            if (string.IsNullOrWhiteSpace(key)) {
                Debug.LogError("Task key cannot be null or whitespace.");
                return false;
            }

            if (duration <= 0) {
                Debug.LogError("Task duration must be greater than zero.");
                return false;
            }

            if (taskDictionary.ContainsKey(key)) {
                Debug.LogError($"Task with the same key already exists: {key}");
                return false;
            }

            var task = new ScheduleTask(key, duration, callback);
            tasks.Add(task);
            taskDictionary[key] = task;
            return true;
        }

        /// <summary>Pauses the task with the given key so it stops accumulating time. Returns false if not found.</summary>
        /// <param name="key">Unique key of the task to pause.</param>
        public bool TryPauseTask(string key) {
            if (key == null || !taskDictionary.TryGetValue(key, out var task)) {
                Debug.LogError($"Task not found: {key}");
                return false;
            }

            task.Pause();
            return true;
        }

        /// <summary>Resumes the task with the given key so it continues accumulating time. Returns false if not found.</summary>
        /// <param name="key">Unique key of the task to resume.</param>
        public bool TryResumeTask(string key) {
            if (key == null || !taskDictionary.TryGetValue(key, out var task)) {
                Debug.LogError($"Task not found: {key}");
                return false;
            }

            task.Resume();
            return true;
        }

        /// <summary>Removes the task with the given key from the active collections without firing its callback. Returns false if not found.</summary>
        /// <param name="key">Unique key of the task to remove.</param>
        public bool TryRemoveTask(string key) {
            if (key == null || !taskDictionary.TryGetValue(key, out var task)) {
                Debug.LogError($"Task not found: {key}");
                return false;
            }

            tasks.Remove(task);
            taskDictionary.Remove(key);
            return true;
        }

        /// <summary>Advances all active tasks by one step; removes completed ones and fires their callbacks in registration order.</summary>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        public void Update(float deltaTime) {
            // Invoke callbacks only after the loop: a callback may add or remove
            // tasks, which would corrupt the indices of the active iteration.
            var index = 0;
            while (index < tasks.Count) {
                var task = tasks[index];
                task.Update(deltaTime);

                if (task.IsCompleted) {
                    tasks.RemoveAt(index);
                    taskDictionary.Remove(task.Key);
                    completedTasks.Add(task);
                }
                else index++;
            }

            // Each task leaves the buffer before its callback runs: if one throws, it is never repeated and
            // the remaining ones fire on the next update.
            while (completedTasks.Count > 0) {
                var task = completedTasks[0];
                completedTasks.RemoveAt(0);
                task.Callback?.Invoke();
            }
        }
        #endregion
    }
}
