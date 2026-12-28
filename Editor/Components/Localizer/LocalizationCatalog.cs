using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Components.Localizer.Editor.Files;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;
using UnityEngine;

namespace WealksPlayground.Components.Localizer.Editor {
    /// <summary>
    /// Editor-only catalog that loads every language and section from the Localizer's StreamingAssets folder
    /// and caches them for the custom Inspector, exposing the available languages, sections, translations, and
    /// a preview language.
    /// </summary>
    // FilePath is mandatory for Save() to persist: without it ScriptableSingleton has no destination and logs a warning instead of writing.
    [FilePath("UserSettings/LocalizationCatalog.asset", FilePathAttribute.Location.ProjectFolder)]
    public class LocalizationCatalog : ScriptableSingleton<LocalizationCatalog> {
        // Public properties
        /// <summary>The languages found in the catalog, ordered by their enum value.</summary>
        public IReadOnlyCollection<LanguageType> Languages => languages;

        /// <summary>The section names found in any of the languages, in alphabetical order.</summary>
        public IReadOnlyCollection<string> Sections => sections;

        /// <summary>The full translation table, keyed by language, then section, then label.</summary>
        public Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>> Translations => translations;

        /// <summary>The language currently selected for previewing translations; persisted when changed.</summary>
        public LanguageType PreviewLanguage {
            get => previewLanguage;
            set {
                if (previewLanguage != value) {
                    previewLanguage = value;
                    Save(true);
                }
            }
        }

        // Editor variables
        [SerializeField]
        private LanguageType previewLanguage;

        // Private variables
        private LanguageType[] languages;
        private string[] sections;
        private Dictionary<string, string[]> sectionLabels;
        private Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>> translations;

        #region Public calls
        /// <summary>Returns the labels defined for the given section, or an empty collection when the section is unknown.</summary>
        /// <param name="section">Section name to look up.</param>
        public IReadOnlyCollection<string> GetLabels(string section) {
            if (sectionLabels != null && sectionLabels.TryGetValue(section, out var labels))
                return labels;

            return Array.Empty<string>();
        }

        /// <summary>Returns the preview-language text for the given key, or <c>[section.label]</c> when it is not found.</summary>
        /// <param name="section">Section name matching the JSON file name without extension.</param>
        /// <param name="label">Key within the section.</param>
        public string GetPreviewText(string section, string label) {
            if (translations != null && translations.TryGetValue(previewLanguage, out var languageSections) && languageSections.TryGetValue(section, out var sectionData) && sectionData.TryGetValue(label, out var value))
                return value;

            return $"[{section}.{label}]";
        }

        /// <summary>Reloads the catalog from disk using the given file format, refreshing the cached languages, sections, and translations.</summary>
        /// <param name="fileHandlingType">Storage format used to read the localization files.</param>
        public void ReloadData(FileHandlingType fileHandlingType) {
            if (!TryLoadLocalizationData(fileHandlingType, out var loadedLanguages, out var loadedSections, out var loadedSectionLabels, out var loadedTranslations)) {
                languages = Array.Empty<LanguageType>();
                sections = Array.Empty<string>();
                sectionLabels = new Dictionary<string, string[]>();
                translations = new Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>>();

                return;
            }

            languages = loadedLanguages;
            sections = loadedSections;
            sectionLabels = loadedSectionLabels;
            translations = loadedTranslations;
        }
        #endregion

        #region Auxiliar functions
        private bool TryLoadLocalizationData(FileHandlingType fileHandlingType, out LanguageType[] outLanguages, out string[] outSections, out Dictionary<string, string[]> outSectionLabels, out Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>> outTranslations) {
            outLanguages = Array.Empty<LanguageType>();
            outSections = Array.Empty<string>();
            outSectionLabels = new Dictionary<string, string[]>();
            outTranslations = new Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>>();

            var rawData = ReadRawDataFromDisk(fileHandlingType);
            if (rawData.Count == 0) {
                Debug.LogWarning("Localization catalog: no language folders found.");
                return false;
            }

            WarnAboutDifferences(rawData);

            // If previewLanguage is not among loaded languages, fall back to the first available.
            if (!rawData.ContainsKey(previewLanguage))
                previewLanguage = rawData.Keys.OrderBy(k => (int)k).First();

            outLanguages = rawData.Keys.OrderBy(k => (int)k).ToArray();
            outSections = rawData.Values.SelectMany(languageSections => languageSections.Keys).Distinct().OrderBy(k => k).ToArray();
            outSectionLabels = rawData.Values.SelectMany(languageSections => languageSections).GroupBy(pair => pair.Key)
                .ToDictionary(group => group.Key, group => group.SelectMany(pair => pair.Value.Keys).Distinct().OrderBy(k => k).ToArray());
            outTranslations = rawData;
            return true;
        }

        private Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>> ReadRawDataFromDisk(FileHandlingType fileHandlingType) {
            var rawData = new Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>>();
            if (!FileHandlerFactory.TryCreate(fileHandlingType, out var handler))
                return rawData;

            var fileReader = new LocalizerEditorStore(handler, new JsonSerializeHandler());
            foreach (var folder in fileReader.ListLocalizerFolders()) {
                if (!Enum.TryParse(folder, out LanguageType language) || language == LanguageType.None)
                    continue;

                rawData[language] = new Dictionary<string, Dictionary<string, string>>();
                foreach (var section in fileReader.ListSections(language)) {
                    var labels = fileReader.LoadSectionLabelsAsync(language, section).GetAwaiter().GetResult();
                    if (labels != null) rawData[language][section] = labels;
                }
            }

            return rawData;
        }

        // The languages are loaded anyway: at runtime one can lack an optional section or some of its labels.
        private void WarnAboutDifferences(Dictionary<LanguageType, Dictionary<string, Dictionary<string, string>>> data) {
            var referenceLanguage = data.Keys.OrderBy(k => (int)k).First();
            var referenceSections = data[referenceLanguage];

            foreach (var (language, languageSections) in data) {
                if (!referenceSections.Keys.ToHashSet().SetEquals(languageSections.Keys))
                    Debug.LogWarning($"Localization catalog: language '{language}' has different sections than '{referenceLanguage}'.");

                foreach (var (section, labels) in languageSections)
                    if (referenceSections.TryGetValue(section, out var referenceLabels) && !referenceLabels.Keys.ToHashSet().SetEquals(labels.Keys))
                        Debug.LogWarning($"Localization catalog: language '{language}', section '{section}' has different labels than '{referenceLanguage}'.");
            }
        }
        #endregion
    }
}
