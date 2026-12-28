using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Systems.Scheduler.Runtime;

namespace WealksPlayground.Systems.Scheduler.Samples {
    /// <summary>Adds, pauses, resumes and removes three tasks with different durations.</summary>
    public class SchedulerOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 16;

        // Editor variables
        [SerializeField]
        private TaskBell[] bells;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private readonly Framework.Scheduler scheduler = new Framework.Scheduler();
        private float timeScale = 1f;

        #region Unity methods
        // The scheduler has no clock of its own: it advances with the time that it receives.
        private void Update() {
            scheduler.Update(Time.deltaTime * timeScale);

            var state = new StringBuilder($"Time scale: ×{timeScale}");
            foreach (var bell in bells)
                state.Append($"\n{bell.Key}: rung {bell.Rings} times");
            stateText.text = state.ToString();
        }
        #endregion

        #region Public methods
        public void AddTask(int index) {
            var bell = bells[index];
            var isAdded = scheduler.TryAddTask(bell.Key, bell.Duration, () => {
                bell.Ring();
                Log($"{bell.Key} finished");
            });
            Log($"TryAddTask({bell.Key}, {bell.Duration})  →  {isAdded}");
        }

        public void PauseTask(int index) {
            Log($"TryPauseTask({bells[index].Key})  →  {scheduler.TryPauseTask(bells[index].Key)}");
        }

        public void ResumeTask(int index) {
            Log($"TryResumeTask({bells[index].Key})  →  {scheduler.TryResumeTask(bells[index].Key)}");
        }

        public void RemoveTask(int index) {
            Log($"TryRemoveTask({bells[index].Key})  →  {scheduler.TryRemoveTask(bells[index].Key)}");
        }

        public void SetTimeScale(int scale) {
            timeScale = scale;
        }
        #endregion

        #region Private methods
        private void Log(string message) {
            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
