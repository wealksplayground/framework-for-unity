using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Logger.Runtime.POCOs;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime;

namespace WealksPlayground.Components.Logger.Runtime.Files {
    /// <summary>
    /// Persists log sessions to <c>persistentDataPath/Logger/</c>, wrapping a <see cref="FileHandler"/> for
    /// the actual file I/O. Owns the Logger-specific domain logic: the storage root, the session file naming,
    /// and the merge that preserves previously flushed messages on each dump.
    /// </summary>
    internal class LoggerStore {
        // Private variables
        private readonly FileHandler fileHandler;
        private readonly SerializeHandler serializeHandler;
        private readonly string rootPath;

        internal LoggerStore(FileHandler fileHandler, SerializeHandler serializeHandler) {
            this.fileHandler = fileHandler;
            this.serializeHandler = serializeHandler;
            // Resolved here because Unity's path API is main-thread only and the store also runs on other threads.
            rootPath = Path.Combine(Application.persistentDataPath, "Logger");
        }

        #region Public calls
        /// <summary>
        /// Appends <paramref name="logMessages"/> to the session file, merging them after any messages already
        /// stored for the session. Returns <c>false</c> if the write fails.
        /// </summary>
        /// <param name="sessionHash">Identifier of the session whose file will be written.</param>
        /// <param name="logMessages">Messages to persist.</param>
        public async Task<bool> TryDumpLogMessagesAsync(string sessionHash, List<LogMessage> logMessages) {
            try {
                Directory.CreateDirectory(rootPath);

                var sessionPath = Path.Combine(rootPath, sessionHash);
                var mergedMessages = new List<LogMessage>();
                if (fileHandler.FileExists(sessionPath)) {
                    var existingContent = await fileHandler.ReadFileAsync(sessionPath).ConfigureAwait(false);
                    if (serializeHandler.TryDeserialize<List<LogMessage>>(existingContent, out var existingMessages))
                        mergedMessages.AddRange(existingMessages);
                }

                mergedMessages.AddRange(logMessages);
                if (!serializeHandler.TrySerialize(mergedMessages, out var content))
                    return false;

                return await fileHandler.WriteFileAsync(sessionPath, content).ConfigureAwait(false);
            }
            catch (Exception ex) { Debug.LogError($"Error dumping log messages for session '{sessionHash}': {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Returns the identifiers of all stored sessions — the files inside the Logger root, without their
        /// extension. Returns an empty list if the root does not exist or an error occurs.
        /// </summary>
        public async Task<IReadOnlyList<string>> ListSessionsAsync() {
            return await Task.Run(() => {
                var sessions = new List<string>();

                try {
                    sessions.AddRange(fileHandler.GetFiles(rootPath));
                }
                catch (Exception ex) { Debug.LogError($"Error listing sessions: {ex.Message}"); }

                return (IReadOnlyList<string>)sessions;
            });
        }

        /// <summary>
        /// Loads the messages stored for the given session. Returns an empty list if the file does not exist or an
        /// error occurs.
        /// </summary>
        /// <param name="sessionHash">Identifier of the session to load.</param>
        public async Task<List<LogMessage>> LoadSessionAsync(string sessionHash) {
            try {
                var sessionPath = Path.Combine(rootPath, sessionHash);
                if (!fileHandler.FileExists(sessionPath)) {
                    Debug.LogError($"Session file for '{sessionHash}' does not exist.");
                    return new List<LogMessage>();
                }

                var content = await fileHandler.ReadFileAsync(sessionPath);
                if (serializeHandler.TryDeserialize<List<LogMessage>>(content, out var messages)) return messages;
            }
            catch (Exception ex) { Debug.LogError($"Error loading session '{sessionHash}': {ex.Message}"); }
            return new List<LogMessage>();
        }

        /// <summary>Deletes the file of the given session. Returns <c>true</c> when it no longer exists; <c>false</c> only on error.</summary>
        /// <param name="sessionHash">Identifier of the session to delete.</param>
        public async Task<bool> DeleteSessionAsync(string sessionHash) {
            // An identifier with a path could delete a file outside the root.
            if (string.IsNullOrEmpty(sessionHash) || Path.GetFileName(sessionHash) != sessionHash) {
                Debug.LogError($"Session identifier '{sessionHash}' is not valid.");
                return false;
            }

            return await Task.Run(() => fileHandler.DeleteFile(Path.Combine(rootPath, sessionHash))).ConfigureAwait(false);
        }
        #endregion
    }
}
