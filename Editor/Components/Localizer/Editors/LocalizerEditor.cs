using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace WealksPlayground.Components.Localizer.Editor.Editors {
    /// <summary>
    /// Custom Inspector for <see cref="Runtime.LocalizerComponent"/> that lets the user choose the mandatory sections and
    /// browse the <see cref="LocalizationCatalog"/> translations, keeping the component's available languages in
    /// sync with the catalog.
    /// </summary>
    [CustomEditor(typeof(Runtime.LocalizerComponent))]
    public class LocalizerEditor : UnityEditor.Editor {
        private const string MANDATORY_SECTIONS_PROPERTY = "mandatorySections";
        private const string FILE_HANDLING_TYPE_PROPERTY = "fileHandlingType";

        // Private variables
        private Dictionary<LanguageType, bool> languageFoldouts = new Dictionary<LanguageType, bool>();
        private Dictionary<string, bool> sectionFoldouts = new Dictionary<string, bool>();

        private static string SectionKey(LanguageType language, string section) => $"{language}/{section}";

        #region Unity methods
        private void OnEnable() {
            serializedObject.Update();
            LocalizationCatalog.instance.ReloadData(GetFileHandlingType());
            // An empty catalog can mean that the files could not be read, so opening the Inspector keeps the stored languages.
            if (LocalizationCatalog.instance.Languages.Count > 0) {
                UpdateAvailableLanguages();
                serializedObject.ApplyModifiedPropertiesWithoutUndo();
            }

            Repaint();
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();

            DrawLocalizerSection();
            EditorGUILayout.Space(20);
            DrawCatalogSection();

            serializedObject.ApplyModifiedProperties();
        }
        #endregion

        #region Private methods
        private void DrawLocalizerSection() {
            EditorGUILayout.PropertyField(serializedObject.FindProperty(FILE_HANDLING_TYPE_PROPERTY), new GUIContent("File Handling Type"));
            DrawMandatorySections();
        }

        private void DrawCatalogSection() {
            EditorGUILayout.LabelField("Localization Catalog", EditorStyles.boldLabel);
            DrawCatalogReload();
            DrawPreviewLanguage();
            DrawTranslations();
        }

        private void DrawMandatorySections() {
            var catalog = LocalizationCatalog.instance;
            var availableSections = catalog.Sections?.ToList() ?? new List<string>();
            var selectedSections = GetSelectedSections();

            var rect = EditorGUILayout.GetControlRect();
            rect = EditorGUI.PrefixLabel(rect, new GUIContent("Mandatory Sections"));

            using (new EditorGUI.DisabledScope(availableSections.Count == 0)) {
                var summary = BuildSelectionSummary(selectedSections);
                if (EditorGUI.DropdownButton(rect, new GUIContent(summary), FocusType.Keyboard))
                    ShowMandatorySectionsMenu(rect, availableSections, selectedSections);
            }
        }

        private void DrawCatalogReload() {
            if (GUILayout.Button("Reload")) {
                LocalizationCatalog.instance.ReloadData(GetFileHandlingType());
                UpdateAvailableLanguages();
                Repaint();
            }
        }

        private void DrawPreviewLanguage() {
            var catalog = LocalizationCatalog.instance;
            var availableLanguages = catalog.Languages?.ToList() ?? new List<LanguageType>();

            if (availableLanguages.Count == 0) {
                using (new EditorGUI.DisabledScope(true))
                    EditorGUILayout.Popup(new GUIContent("Preview Language"), 0, new[] { new GUIContent("No languages available") });
                return;
            }

            var labels = availableLanguages.Select(l => new GUIContent(l.ToString())).ToArray();
            var currentIndex = availableLanguages.IndexOf(catalog.PreviewLanguage);
            if (currentIndex < 0) currentIndex = 0;

            var selectedIndex = EditorGUILayout.Popup(new GUIContent("Preview Language"), currentIndex, labels);
            if (selectedIndex != currentIndex) {
                catalog.PreviewLanguage = availableLanguages[selectedIndex];
                Repaint();
            }
        }

        private void DrawTranslations() {
            var catalog = LocalizationCatalog.instance;
            var translations = catalog.Translations;

            if (translations == null || translations.Count == 0) {
                EditorGUILayout.HelpBox("No translations loaded.", MessageType.Info);
                return;
            }

            var columnWidth = (EditorGUIUtility.currentViewWidth - EditorGUIUtility.labelWidth) / 2f;

            foreach (var (language, languageSections) in translations) {
                if (!languageFoldouts.ContainsKey(language))
                    languageFoldouts[language] = false;

                // Foldout outside DisabledGroup so it remains interactive.
                languageFoldouts[language] = EditorGUILayout.Foldout(languageFoldouts[language], language.ToString(), true);

                if (!languageFoldouts[language])
                    continue;

                using (new EditorGUI.IndentLevelScope()) {
                    foreach (var (section, labels) in languageSections) {
                        var sectionKey = SectionKey(language, section);
                        if (!sectionFoldouts.ContainsKey(sectionKey))
                            sectionFoldouts[sectionKey] = false;

                        sectionFoldouts[sectionKey] = EditorGUILayout.Foldout(sectionFoldouts[sectionKey], section, true);

                        if (!sectionFoldouts[sectionKey])
                            continue;

                        using (new EditorGUI.IndentLevelScope())
                        using (new EditorGUI.DisabledScope(true)) {
                            foreach (var (labelKey, labelValue) in labels) {
                                EditorGUILayout.BeginHorizontal();
                                EditorGUILayout.LabelField(labelKey, GUILayout.Width(columnWidth));
                                EditorGUILayout.LabelField(labelValue, GUILayout.Width(columnWidth));
                                EditorGUILayout.EndHorizontal();
                            }
                        }
                    }
                }
            }
        }

        private void ShowMandatorySectionsMenu(Rect rect, List<string> availableSections, List<string> selectedSections) {
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("None"), selectedSections.Count == 0, () => SetMandatorySections(new List<string>()));
            menu.AddItem(new GUIContent("All sections"), selectedSections.Count == availableSections.Count && availableSections.Count > 0, () => SetMandatorySections(availableSections));
            menu.AddSeparator("");

            foreach (var section in availableSections) {
                var capturedSection = section;
                menu.AddItem(new GUIContent(section), selectedSections.Contains(section), () => ToggleMandatorySection(capturedSection));
            }

            menu.DropDown(rect);
        }

        private void UpdateAvailableLanguages() {
            var languages = LocalizationCatalog.instance.Languages;
            var availableLanguagesProp = serializedObject.FindProperty("availableLanguages");
            availableLanguagesProp.arraySize = languages.Count;

            var index = 0;
            foreach (var language in languages)
                availableLanguagesProp.GetArrayElementAtIndex(index++).enumValueIndex = (int)language;
        }
        #endregion

        #region Auxiliar functions
        private FileHandlingType GetFileHandlingType() {
            return (FileHandlingType)serializedObject.FindProperty(FILE_HANDLING_TYPE_PROPERTY).enumValueIndex;
        }

        private List<string> GetSelectedSections() {
            var result = new List<string>();
            var property = serializedObject.FindProperty(MANDATORY_SECTIONS_PROPERTY);
            for (int i = 0; i < property.arraySize; i++)
                result.Add(property.GetArrayElementAtIndex(i).stringValue);
            return result;
        }

        private static string BuildSelectionSummary(List<string> selectedSections) {
            if (selectedSections.Count == 0) return "None";
            if (selectedSections.Count <= 3) return string.Join(", ", selectedSections);
            return $"{selectedSections.Count} selected";
        }

        private void ToggleMandatorySection(string section) {
            var updated = GetSelectedSections();
            if (updated.Contains(section)) updated.Remove(section);
            else updated.Add(section);
            SetMandatorySections(updated);
        }

        private void SetMandatorySections(List<string> sections) {
            // GenericMenu callbacks are deferred — create a fresh SerializedObject to avoid stale state.
            var freshSerializedObject = new SerializedObject(target);
            var property = freshSerializedObject.FindProperty(MANDATORY_SECTIONS_PROPERTY);
            property.ClearArray();
            for (int i = 0; i < sections.Count; i++) {
                property.InsertArrayElementAtIndex(i);
                property.GetArrayElementAtIndex(i).stringValue = sections[i];
            }
            freshSerializedObject.ApplyModifiedProperties();
            Repaint();
        }
        #endregion
    }
}
