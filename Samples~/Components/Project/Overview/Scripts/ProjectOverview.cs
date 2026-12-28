using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Components.Project.Runtime;

namespace WealksPlayground.Components.Project.Samples {
    /// <summary>Loads the data of the project, which never changes, and the data of the user, which is saved.</summary>
    public class ProjectOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 13;

        // Editor variables
        [SerializeField]
        private ProjectComponent projectComponent;
        [SerializeField]
        private TMP_Text projectText;
        [SerializeField]
        private TMP_Text userText;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private bool isInitialized;

        #region Unity methods
        private void Start() {
            Refresh();
        }
        #endregion

        #region Public methods
        public async void InitializeProject() {
            await projectComponent.Project.InitializeAsync();
            isInitialized = projectComponent.Project.ProjectData.Name != null;
            Log("InitializeAsync()");
        }

        public async void ChangeLanguage(int language) {
            var isChanged = await projectComponent.Project.TryChangeLanguageAsync((LanguageType)language);
            Log($"TryChangeLanguageAsync({(LanguageType)language})  →  {isChanged}");
        }

        public void DeleteSampleFiles() {
            SavedFiles.Delete();
            Log("Sample files deleted");
        }
        #endregion

        #region Private methods
        private void Log(string message) {
            // The scene may have been closed while the file was being read.
            if (this == null)
                return;

            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
            Refresh();
        }

        private void Refresh() {
            stateText.text = $"Initialized: {isInitialized}";
            if (!isInitialized)
                return;

            var data = projectComponent.Project.ProjectData;
            projectText.text = $"<b>ProjectData</b>\nName: {data.Name}\nVersion: {data.Version}\nDefault language: {data.DefaultLanguage}\n" +
                $"Included languages:\n{string.Join(", ", data.IncludedLanguages.Select(language => language.ToString()))}\nMinimum log level: {data.MinimumLogLevel}";
            userText.text = $"<b>UserData</b>\nSelected language:\n{projectComponent.Project.UserData.SelectedLanguage}";
        }
        #endregion
    }
}
