using UnityEngine;
using UnityEngine.UI;
using WealksPlayground.Components.Localizer.Runtime;
using WealksPlayground.Components.Localizer.Runtime.Enums;

namespace WealksPlayground.Components.Localizer.Samples {
    /// <summary>Main menu of a game that changes its language without loading the scene again.</summary>
    public class MainMenu : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private LocalizerComponent localizerComponent;
        [SerializeField]
        private LanguageType initialLanguage;
        [SerializeField]
        private LocalizedText[] texts;
        [SerializeField]
        private Button[] languageButtons;
        [SerializeField]
        private LanguageType[] languages;

        #region Unity methods
        private async void Start() {
            await localizerComponent.Localizer.InitializeAsync(initialLanguage);
            Refresh();
        }
        #endregion

        #region Public methods
        public async void ChangeLanguage(int index) {
            if (await localizerComponent.Localizer.TryChangeLanguageAsync(languages[index]))
                Refresh();
        }
        #endregion

        #region Private methods
        private void Refresh() {
            // The scene may have been closed while the files were being read.
            if (this == null)
                return;

            foreach (var text in texts)
                text.Refresh(localizerComponent.Localizer);
            for (var i = 0; i < languages.Length; i++)
                languageButtons[i].interactable = languages[i] != localizerComponent.Localizer.Language;
        }
        #endregion
    }
}
