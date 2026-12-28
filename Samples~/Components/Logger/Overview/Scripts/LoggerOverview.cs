using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.Logger.Runtime;
using WealksPlayground.Components.Logger.Runtime.Enums;

namespace WealksPlayground.Components.Logger.Samples {
    /// <summary>Writes a message of any level and reads the saved sessions. Each stack grows with the registered messages of its level.</summary>
    public class LoggerOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 14;

        // Editor variables
        [SerializeField]
        private LoggerComponent loggerComponent;
        [SerializeField]
        private Transform[] stacks;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private readonly int[] counts = new int[6];
        private LogLevelType minimumLevel;
        private string lastSession;

        #region Unity methods
        private void Start() {
            BeginSession();
        }

        private void Update() {
            for (var i = 0; i < stacks.Length; i++)
                for (var j = 0; j < stacks[i].childCount; j++)
                    stacks[i].GetChild(j).gameObject.SetActive(j < counts[i]);
            stateText.text = $"Minimum level: {minimumLevel}\nRegistered messages: {counts.Sum()}";
        }
        #endregion

        #region Public methods
        // The messages below the minimum level reach the console, but not the file.
        public void SetMinimumLevel(int level) {
            minimumLevel = (LogLevelType)level;
            loggerComponent.Logger.Initialize(minimumLevel);
            Log($"Initialize({minimumLevel})");
        }

        public void Write(int level) {
            var logger = loggerComponent.Logger;
            var logLevel = (LogLevelType)level;
            switch (logLevel) {
                case LogLevelType.Trace:
                    logger.Trace("The door is 2 metres away");
                    break;
                case LogLevelType.Debug:
                    logger.Debug("The key fits in the lock");
                    break;
                case LogLevelType.Information:
                    logger.Information("The door is open");
                    break;
                case LogLevelType.Warning:
                    logger.Warning("The door has no sound");
                    break;
                case LogLevelType.Error:
                    logger.Error("The next room was not found");
                    break;
                case LogLevelType.Critical:
                    logger.Critical("The level cannot continue");
                    break;
            }

            if (logLevel >= minimumLevel)
                counts[level - 1]++;
        }

        public async void Flush() {
            await loggerComponent.Logger.FlushAsync();
            Log("FlushAsync()");
        }

        public async void ListSessions() {
            var sessions = await loggerComponent.Logger.GetSessionsAsync();
            lastSession = sessions.OrderBy(session => session).LastOrDefault();
            Log($"GetSessionsAsync  →  {sessions.Count} sessions");
        }

        public async void ReadLastSession() {
            if (lastSession == null) {
                Log("Get the sessions first");
                return;
            }

            var logMessages = await loggerComponent.Logger.GetSessionAsync(lastSession);
            Log($"GetSessionAsync  →  {logMessages.Count} messages");
            foreach (var logMessage in logMessages.TakeLast(6))
                Log($"   {logMessage.LogLevel}: {logMessage.Message}");
        }

        // The list also has the sessions of your game, and the sample does not delete those.
        public async void DeleteLastSession() {
            if (lastSession == null) {
                Log("Get the sessions first");
                return;
            }

            if (!await SavedFiles.IsFromSampleAsync(loggerComponent.Logger, lastSession)) {
                Log("That session is not from a sample");
                return;
            }

            Log($"DeleteSessionAsync  →  {await loggerComponent.Logger.DeleteSessionAsync(lastSession)}");
            BeginSession();
        }

        public async void DeleteSampleFiles() {
            await SavedFiles.DeleteAsync(loggerComponent.Logger);
            Log("Sample files deleted");
            BeginSession();
        }
        #endregion

        #region Private methods
        private void BeginSession() {
            // The scene may have been closed while the files were being deleted.
            if (this == null)
                return;

            lastSession = null;
            Array.Clear(counts, 0, counts.Length);
            SetMinimumLevel((int)LogLevelType.Trace);
            SavedFiles.MarkSession(loggerComponent.Logger);
            counts[(int)LogLevelType.Information - 1]++;
        }

        private void Log(string message) {
            // The scene may have been closed while the file was being written.
            if (this == null)
                return;

            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
