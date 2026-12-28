using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.Logger.Runtime;
using WealksPlayground.Components.Logger.Runtime.Enums;

namespace WealksPlayground.Components.Logger.Samples {
    /// <summary>Terminal that reads the log of any session, also the ones of other days.</summary>
    public class LogViewer : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private LoggerComponent loggerComponent;
        [SerializeField]
        private LogLevelType minimumLevel;
        [SerializeField]
        private int maxLines;
        [SerializeField]
        private GameObject panel;
        [SerializeField]
        private TMP_Text sessionText;
        [SerializeField]
        private TMP_Text linesText;

        // Private variables
        private List<string> sessions = new List<string>();
        private int sessionIndex;

        #region Unity methods
        private void Awake() {
            loggerComponent.Logger.Initialize(minimumLevel);
            SavedFiles.MarkSession(loggerComponent.Logger);
            panel.SetActive(false);
        }
        #endregion

        #region Public methods
        // The messages of this session may still be in memory, so they are written first.
        public async void Open() {
            await loggerComponent.Logger.FlushAsync();
            sessions = (await loggerComponent.Logger.GetSessionsAsync()).OrderBy(session => session).ToList();
            if (this == null || sessions.Count == 0)
                return;

            panel.SetActive(true);
            ShowSession(sessions.Count - 1);
        }

        public void Close() {
            panel.SetActive(false);
        }

        public void ShowPrevious() {
            ShowSession(Mathf.Max(0, sessionIndex - 1));
        }

        public void ShowNext() {
            ShowSession(Mathf.Min(sessions.Count - 1, sessionIndex + 1));
        }

        public async void DeleteSampleFiles() {
            await SavedFiles.DeleteAsync(loggerComponent.Logger);
            SavedFiles.MarkSession(loggerComponent.Logger);
            if (this == null)
                return;

            sessions.Clear();
            panel.SetActive(true);
            sessionText.text = "No sessions";
            linesText.text = "Sample files deleted";
        }
        #endregion

        #region Private methods
        private async void ShowSession(int index) {
            if (sessions.Count == 0)
                return;

            sessionIndex = index;
            var logMessages = await loggerComponent.Logger.GetSessionAsync(sessions[index]);
            if (this == null || sessionIndex != index)
                return;

            var lines = new StringBuilder();
            foreach (var logMessage in logMessages.TakeLast(maxLines))
                lines.AppendLine($"{logMessage.RegisteredDate:HH:mm:ss}  {(logMessage.LogLevel >= LogLevelType.Warning ? "<color=#E0524A>" : "<color=#EFEAE0>")}{logMessage.Message}</color>");
            sessionText.text = $"Session {index + 1} of {sessions.Count}";
            linesText.text = lines.ToString();
        }
        #endregion
    }
}
