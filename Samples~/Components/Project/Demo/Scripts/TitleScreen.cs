using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WealksPlayground.Components.Project.Runtime;

namespace WealksPlayground.Components.Project.Samples {
    /// <summary>Title screen that takes the name, the version and the languages of the game from its project file.</summary>
    public class TitleScreen : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private ProjectComponent projectComponent;
        [SerializeField]
        private TMP_Text nameText;
        [SerializeField]
        private TMP_Text versionText;
        [SerializeField]
        private TMP_Text languageText;
        [SerializeField]
        private Button deleteButton;

        #region Unity methods
        private async void Start() {
            await projectComponent.Project.InitializeAsync();
            Refresh();
        }
        #endregion

        #region Public methods
        // The choice is saved, so the game starts with this language the next time.
        public async void ChangeLanguage() {
            var languages = projectComponent.Project.ProjectData.IncludedLanguages;
            var index = Array.IndexOf(languages, projectComponent.Project.UserData.SelectedLanguage);
            if (await projectComponent.Project.TryChangeLanguageAsync(languages[(index + 1) % languages.Length]))
                Refresh();
        }

        public void DeleteSampleFiles() {
            SavedFiles.Delete();
            Refresh();
        }
        #endregion

        #region Private methods
        private void Refresh() {
            // The scene may have been closed while the file was being read.
            if (this == null)
                return;

            nameText.text = projectComponent.Project.ProjectData.Name.ToUpperInvariant();
            versionText.text = $"Version {projectComponent.Project.ProjectData.Version}";
            languageText.text = projectComponent.Project.UserData.SelectedLanguage.ToString();
            deleteButton.interactable = SavedFiles.Exist();
        }
        #endregion
    }
}
