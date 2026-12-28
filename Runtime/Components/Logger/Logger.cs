using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using WealksPlayground.Components.Logger.Runtime.Files;
using WealksPlayground.Components.Logger.Runtime.Enums;
using WealksPlayground.Components.Logger.Runtime.POCOs;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

namespace WealksPlayground.Components.Logger.Runtime {
    /// <summary>
    /// Buffers log messages in memory and dumps them to disk through the configured file handler. Built by
    /// <see cref="LoggerComponent"/> from the Inspector configuration. Until <see cref="Initialize"/> sets a
    /// minimum level, the messages only reach the Unity console.
    /// </summary>
    public class Logger {
        // Private variables
        private readonly int maxLogMessages;
        private readonly LoggerStore store;
        private readonly List<LogMessage> logMessages;
        private readonly object bufferLock;
        private readonly SemaphoreSlim dumpLock;
        private readonly string sessionHash;
        private LogLevelType minimumLogLevel;

        internal Logger(int maxLogMessages, FileHandlingType fileHandlingType) {
            if (FileHandlerFactory.TryCreate(fileHandlingType, out var handler))
                store = new LoggerStore(handler, new JsonSerializeHandler());
            else
                UnityEngine.Debug.LogError($"File handling type '{fileHandlingType}' is not valid. Logger file dumping is disabled.");

            this.maxLogMessages = maxLogMessages;
            logMessages = new List<LogMessage>();
            bufferLock = new object();
            dumpLock = new SemaphoreSlim(1, 1);
            sessionHash = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid().ToString("N")[..8]}";
        }

        #region Public calls
        /// <summary>Initializes the logger with the specified minimum log level.</summary>
        /// <param name="minimumLogLevel">The minimum log level to log.</param>
        public void Initialize(LogLevelType minimumLogLevel) {
            this.minimumLogLevel = minimumLogLevel;
        }

        /// <summary>Registers a message with the trace level and writes it to the Unity console.</summary>
        /// <param name="message">The log message content.</param>
        public void Trace(string message) {
            RegisterLogMessage(message, LogLevelType.Trace);
            UnityEngine.Debug.Log($"[TRACE] {message}");
        }

        /// <summary>Registers a message with the debug level and writes it to the Unity console.</summary>
        /// <param name="message">The log message content.</param>
        public void Debug(string message) {
            RegisterLogMessage(message, LogLevelType.Debug);
            UnityEngine.Debug.Log($"[DEBUG] {message}");
        }

        /// <summary>Registers a message with the information level and writes it to the Unity console.</summary>
        /// <param name="message">The log message content.</param>
        public void Information(string message) {
            RegisterLogMessage(message, LogLevelType.Information);
            UnityEngine.Debug.Log($"[INFO] {message}");
        }

        /// <summary>Registers a message with the warning level and writes it to the Unity console.</summary>
        /// <param name="message">The log message content.</param>
        public void Warning(string message) {
            RegisterLogMessage(message, LogLevelType.Warning);
            UnityEngine.Debug.LogWarning($"[WARNING] {message}");
        }

        /// <summary>Registers a message with the error level and writes it to the Unity console.</summary>
        /// <param name="message">The log message content.</param>
        public void Error(string message) {
            RegisterLogMessage(message, LogLevelType.Error);
            UnityEngine.Debug.LogError($"[ERROR] {message}");
        }

        /// <summary>Registers a message with the critical level and writes it to the Unity console.</summary>
        /// <param name="message">The log message content.</param>
        public void Critical(string message) {
            RegisterLogMessage(message, LogLevelType.Critical);
            UnityEngine.Debug.LogError($"[CRITICAL] {message}");
        }

        /// <summary>
        /// Persists every pending message, waiting first for any dump already in progress. It never needs the
        /// calling thread to complete, so shutdown paths can block on the returned task.
        /// </summary>
        public async Task FlushAsync() {
            await TryDumpLogsToFileAsync().ConfigureAwait(false);
        }

        /// <summary>Returns the identifiers of the stored sessions, or an empty list when there is no valid file handler.</summary>
        public async Task<IReadOnlyList<string>> GetSessionsAsync() {
            if (store == null) {
                UnityEngine.Debug.LogError("Logger is not initialized with a valid file handler.");
                return Array.Empty<string>();
            }

            return await store.ListSessionsAsync();
        }

        /// <summary>
        /// Loads the messages of a stored session. Returns an empty list when the session does not exist, cannot be
        /// read, or there is no valid file handler.
        /// </summary>
        /// <param name="sessionHash">Identifier of the session to load.</param>
        public async Task<List<LogMessage>> GetSessionAsync(string sessionHash) {
            if (store == null) {
                UnityEngine.Debug.LogError("Logger is not initialized with a valid file handler.");
                return new List<LogMessage>();
            }

            return await store.LoadSessionAsync(sessionHash);
        }

        /// <summary>
        /// Deletes a stored session, waiting first for any dump already in progress. The messages in memory of the
        /// current session are discarded with it, or the next dump would create its file again. Returns <c>true</c>
        /// when the session no longer exists; <c>false</c> only on error.
        /// </summary>
        /// <param name="sessionHash">Identifier of the session to delete.</param>
        public async Task<bool> DeleteSessionAsync(string sessionHash) {
            if (store == null) {
                UnityEngine.Debug.LogError("Logger is not initialized with a valid file handler.");
                return false;
            }

            await dumpLock.WaitAsync().ConfigureAwait(false);
            try {
                if (!await store.DeleteSessionAsync(sessionHash).ConfigureAwait(false))
                    return false;

                if (sessionHash == this.sessionHash)
                    lock (bufferLock)
                        logMessages.Clear();

                return true;
            }
            finally { dumpLock.Release(); }
        }
        #endregion

        #region Private methods
        private void RegisterLogMessage(string message, LogLevelType logLevel) {
            if (minimumLogLevel != LogLevelType.None && logLevel >= minimumLogLevel) {
                bool isBufferFull;
                lock (bufferLock) {
                    logMessages.Add(new LogMessage {
                        Message = message,
                        LogLevel = logLevel,
                        RegisteredDate = DateTime.Now
                    });
                    isBufferFull = maxLogMessages > 0 && logMessages.Count > maxLogMessages;
                }

                // A dump in progress is left alone: queueing another one per message would pile them up.
                if (isBufferFull && dumpLock.CurrentCount > 0)
                    _ = TryDumpLogsToFileAsync();
            }
        }

        // ConfigureAwait(false) throughout: resuming on the main thread would deadlock a caller that blocks on
        // the flush while quitting. The buffer is locked because the dump therefore finishes on another thread.
        private async Task<bool> TryDumpLogsToFileAsync() {
            if (store == null)
                return false;

            await dumpLock.WaitAsync().ConfigureAwait(false);
            try {
                List<LogMessage> snapshot;
                lock (bufferLock)
                    snapshot = new List<LogMessage>(logMessages);

                if (snapshot.Count == 0)
                    return true;

                var dumped = await store.TryDumpLogMessagesAsync(sessionHash, snapshot).ConfigureAwait(false);
                if (dumped)
                    lock (bufferLock)
                        logMessages.RemoveRange(0, snapshot.Count);

                return dumped;
            }
            finally { dumpLock.Release(); }
        }
        #endregion
    }
}
