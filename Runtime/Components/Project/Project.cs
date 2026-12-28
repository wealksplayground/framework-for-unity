using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Components.Project.Runtime.Files;
using WealksPlayground.Components.Project.Runtime.POCOs;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

namespace WealksPlayground.Components.Project.Runtime {
    /// <summary>
    /// Loads the project definition and the per-user preferences through the configured file handler, and
    /// exposes the current selection for the session. Built by <see cref="ProjectComponent"/> from the
    /// Inspector configuration. Call <see cref="InitializeAsync"/> before use.
    /// </summary>
    public class Project {
        // Public properties
        /// <summary>The loaded project definition. Has default values until <see cref="InitializeAsync"/> succeeds.</summary>
        public ProjectData ProjectData => projectData;
        /// <summary>The user preferences. Has default values until <see cref="InitializeAsync"/> succeeds.</summary>
        public UserData UserData => userData;

        // Private variables
        private readonly ProjectStore store;
        private ProjectData projectData;
        private UserData userData;

        internal Project(FileHandlingType fileHandlingType) {
            if (FileHandlerFactory.TryCreate(fileHandlingType, out var handler))
                store = new ProjectStore(handler, new JsonSerializeHandler());
            else
                Debug.LogError($"File handling type '{fileHandlingType}' is not valid. Project file handling is disabled.");
        }

        #region Public calls
        /// <summary>
        /// Loads the project definition and the user preferences. When the user file is missing, empty or not
        /// valid, writes a new one with the default language of the project. On failure it logs an error and the
        /// loaded data does not change.
        /// </summary>
        public async Task InitializeAsync() {
            if (store == null) {
                Debug.LogError("Project is not initialized with a valid file handler.");
                return;
            }

            var project = await store.LoadProjectAsync();
            if (!project.HasValue) {
                Debug.LogError("Failed to load project data.");
                return;
            }

            var user = await store.LoadUserAsync();
            if (!user.HasValue) {
                user = new UserData { SelectedLanguage = project.Value.DefaultLanguage };
                if (!await store.TryWriteUserDataAsync(user.Value)) {
                    Debug.LogError("Failed to write user data.");
                    return;
                }
            }

            projectData = project.Value;
            userData = user.Value;
        }

        /// <summary>
        /// Selects <paramref name="language"/> and saves it in the user file. Returns <c>false</c>, keeping the
        /// previous language, when there is no valid file handler or the file cannot be written.
        /// </summary>
        /// <param name="language">The language to select and save.</param>
        public async Task<bool> TryChangeLanguageAsync(LanguageType language) {
            if (store == null) {
                Debug.LogError("Project is not initialized with a valid file handler.");
                return false;
            }

            var oldLanguage = userData.SelectedLanguage;
            userData.SelectedLanguage = language;
            if (await store.TryWriteUserDataAsync(userData))
                return true;

            userData.SelectedLanguage = oldLanguage;
            return false;
        }
        #endregion
    }
}
