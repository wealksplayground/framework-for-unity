using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.Localizer.Runtime;
using WealksPlayground.Components.Localizer.Runtime.Enums;

namespace WealksPlayground.Components.Localizer.Samples {
    /// <summary>Shows a sign for each section with its labels. The common section is mandatory and the others are optional.</summary>
    public class LocalizerOverview : MonoBehaviour {
        /// <summary>Sign that shows some labels of a section.</summary>
        [Serializable]
        private struct Sign {
            public string Section;
            public string[] Labels;
            public TMP_Text Text;
        }

        private const int MAX_MESSAGES = 13;

        // Editor variables
        [SerializeField]
        private LocalizerComponent localizerComponent;
        [SerializeField]
        private Sign[] signs;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private readonly HashSet<string> loadedSections = new HashSet<string>();

        #region Unity methods
        private void Start() {
            Refresh();
        }
        #endregion

        #region Public methods
        // It only loads the mandatory sections, which are chosen in the component.
        public async void InitializeLocalizer() {
            await localizerComponent.Localizer.InitializeAsync(LanguageType.English);
            loadedSections.Clear();
            loadedSections.Add(signs[0].Section);
            Log("InitializeAsync(English)");
        }

        public async void ChangeLanguage(int language) {
            var isChanged = await localizerComponent.Localizer.TryChangeLanguageAsync((LanguageType)language);
            Log($"TryChangeLanguageAsync({(LanguageType)language})  →  {isChanged}");
        }

        public async void AddSection(string section) {
            var isAdded = await localizerComponent.Localizer.TryAddSectionAsync(section);
            if (isAdded)
                loadedSections.Add(section);
            Log($"TryAddSectionAsync({section})  →  {isAdded}");
        }

        public void RemoveSection(string section) {
            var isRemoved = localizerComponent.Localizer.TryRemoveSection(section);
            if (isRemoved)
                loadedSections.Remove(section);
            Log($"TryRemoveSection({section})  →  {isRemoved}");
        }

        // A missing label returns its name, so it is easy to find in the game.
        public void GetMissingLabel() {
            Log($"GetLabel  →  {localizerComponent.Localizer.GetLabel(signs[0].Section, "missing")}");
        }
        #endregion

        #region Private methods
        private void Log(string message) {
            // The scene may have been closed while the files were being read.
            if (this == null)
                return;

            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
            Refresh();
        }

        private void Refresh() {
            var localizer = localizerComponent.Localizer;
            foreach (var sign in signs) {
                var text = new StringBuilder($"<b>{sign.Section}</b>");
                foreach (var label in sign.Labels)
                    text.Append($"\n{(loadedSections.Contains(sign.Section) ? localizer.GetLabel(sign.Section, label) : "—")}");
                sign.Text.text = text.ToString();
            }

            stateText.text = $"Language: {localizer.Language}\nAvailable: {string.Join(", ", localizer.AvailableLanguages)}\n" +
                $"Sections: {(loadedSections.Count > 0 ? string.Join(", ", loadedSections.OrderBy(section => section)) : "none")}";
        }
        #endregion
    }
}
