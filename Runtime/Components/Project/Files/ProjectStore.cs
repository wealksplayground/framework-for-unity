using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Project.Runtime.POCOs;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime;

namespace WealksPlayground.Components.Project.Runtime.Files {
    /// <summary>
    /// Reads the read-only project definition from <c>StreamingAssets/Project/</c> and persists the per-user
    /// preferences under <c>persistentDataPath/Project/</c>, wrapping a <see cref="FileHandler"/> for the actual
    /// file I/O. Owns the Project-specific domain logic: the storage roots, the file naming, and the
    /// serialization of each data block.
    /// </summary>
    internal class ProjectStore {
        // Private variables
        private readonly FileHandler fileHandler;
        private readonly SerializeHandler serializeHandler;

        internal ProjectStore(FileHandler fileHandler, SerializeHandler serializeHandler) {
            this.fileHandler = fileHandler;
            this.serializeHandler = serializeHandler;
        }

        #region Public calls
        /// <summary>
        /// Reads and deserializes the project definition. Returns <c>null</c> if the file does not exist, is
        /// empty, or cannot be deserialized.
        /// </summary>
        public async Task<ProjectData?> LoadProjectAsync() {
            try {
                var projectPath = GetProjectPath();
                if (!fileHandler.FileExists(projectPath)) {
                    Debug.LogError("Project file does not exist.");
                    return null;
                }

                var content = await fileHandler.ReadFileAsync(projectPath);
                if (string.IsNullOrEmpty(content)) {
                    Debug.LogError("Project file is empty.");
                    return null;
                }

                if (!serializeHandler.TryDeserialize<ProjectData?>(content, out var projectData) || projectData == null) {
                    Debug.LogError("Failed to deserialize project file.");
                    return null;
                }

                return projectData;
            }
            catch (Exception ex) { Debug.LogError($"Error loading project data: {ex.Message}"); }
            return null;
        }

        /// <summary>
        /// Reads and deserializes the stored user preferences. Returns <c>null</c> if the file does not exist, is
        /// empty, or cannot be deserialized.
        /// </summary>
        public async Task<UserData?> LoadUserAsync() {
            try {
                var userPath = GetUserPath();
                if (!fileHandler.FileExists(userPath)) {
                    Debug.LogWarning("User file does not exist.");
                    return null;
                }

                var content = await fileHandler.ReadFileAsync(userPath);
                if (string.IsNullOrEmpty(content)) {
                    Debug.LogWarning("User file is empty.");
                    return null;
                }

                if (!serializeHandler.TryDeserialize<UserData?>(content, out var userData) || userData == null) {
                    Debug.LogWarning("Failed to deserialize user file.");
                    return null;
                }

                return userData;
            }
            catch (Exception ex) { Debug.LogError($"Error loading user data: {ex.Message}"); }
            return null;
        }

        /// <summary>Persists the given user preferences, overwriting any previous file. Returns <c>false</c> on error.</summary>
        /// <param name="userData">The preferences to write.</param>
        public async Task<bool> TryWriteUserDataAsync(UserData userData) {
            try {
                if (!serializeHandler.TrySerialize(userData, out var content)) {
                    Debug.LogError("Failed to serialize user data.");
                    return false;
                }

                return await fileHandler.WriteFileAsync(GetUserPath(), content);
            }
            catch (Exception ex) { Debug.LogError($"Error writing user data: {ex.Message}"); }
            return false;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Returns the path (without extension) to the project definition inside StreamingAssets.</summary>
        private static string GetProjectPath() {
            return Path.Combine(Application.streamingAssetsPath, "Project", "project");
        }

        /// <summary>Returns the path (without extension) to the user preferences inside the persistent data path.</summary>
        private static string GetUserPath() {
            return Path.Combine(Application.persistentDataPath, "Project", "user");
        }
        #endregion
    }
}
