using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Components.Localizer.Runtime.Helpers;
using WealksPlayground.Components.Localizer.Runtime.Files;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace WealksPlayground.Components.Localizer.Runtime {
    /// <summary>
    /// Provides runtime text localization. Built by <see cref="LocalizerComponent"/> from the Inspector
    /// configuration. Call <see cref="InitializeAsync"/> before use.
    /// </summary>
    public sealed class Localizer {
        // Public properties
        /// <summary>Languages configured as available for this build, set from the custom Inspector.</summary>
        public LanguageType[] AvailableLanguages => availableLanguages;

        /// <summary>The language that is currently active.</summary>
        public LanguageType Language => language;

        // Private variables
        private readonly List<string> mandatorySections;
        private readonly List<string> optionalSections;
        private readonly LanguageType[] availableLanguages;
        private readonly LocalizerStore sectionLoader;
        private readonly Translator translator;
        private LanguageType language;

        internal Localizer(List<string> mandatorySections, FileHandlingType fileHandlingType, LanguageType[] availableLanguages) {
            this.mandatorySections = mandatorySections;
            this.availableLanguages = availableLanguages;
            optionalSections = new List<string>();
            translator = new Translator(new Dictionary<string, Dictionary<string, string>>());

            if (FileHandlerFactory.TryCreate(fileHandlingType, out var handler)) sectionLoader = new LocalizerStore(handler, new JsonSerializeHandler());
            else Debug.LogError($"File handling type '{fileHandlingType}' is not valid. Localizer cannot read translation files.");
        }

        #region Public calls
        /// <summary>
        /// Loads mandatory sections for <paramref name="initialLanguage"/> and activates it. Logs an error and changes
        /// nothing when the language is not available or a mandatory section is missing.
        /// Must be awaited before calling any other member. The file handler is resolved at construction from the
        /// <c>FileHandlingType</c> selected in the Inspector.
        /// </summary>
        /// <param name="initialLanguage">The language to activate.</param>
        public async Task InitializeAsync(LanguageType initialLanguage) {
            if (sectionLoader == null) {
                Debug.LogError("Localizer file handler is not available. Check the selected File Handling Type.");
                return;
            }

            if (initialLanguage == LanguageType.None || Array.IndexOf(availableLanguages, initialLanguage) < 0) {
                Debug.LogError($"Language '{initialLanguage}' is not available.");
                return;
            }

            var translations = await GetTranslationsAsync(initialLanguage, mandatorySections);
            if (!HasMandatorySections(translations, initialLanguage)) return;

            language = initialLanguage;
            optionalSections.Clear();
            translator.SetTranslations(translations);
        }

        /// <summary>
        /// Returns the localized text for the given key.
        /// Returns <c>[section.label]</c> if not initialized or the key is not found.
        /// </summary>
        /// <param name="section">Section name matching the JSON file name without extension.</param>
        /// <param name="label">Key within the section.</param>
        public string GetLabel(string section, string label) {
            if (translator == null) {
                Debug.LogError("Localizer is not initialized.");
                return $"[{section}.{label}]";
            }

            return translator.GetLabel(section, label);
        }

        /// <summary>
        /// Loads and registers an optional translation section for the current language.
        /// Returns <c>false</c> if already loaded, the file does not exist, or the file handler is not available.
        /// </summary>
        /// <param name="section">Section name matching the JSON file name without extension.</param>
        public async Task<bool> TryAddSectionAsync(string section) {
            if (sectionLoader == null) {
                Debug.LogError("Localizer file handler is not available. Check the selected File Handling Type.");
                return false;
            }

            var labels = await sectionLoader.LoadSectionLabelsAsync(language, section);
            if (labels == null) {
                Debug.LogError($"Section '{section}' does not exist for language '{language}'.");
                return false;
            }

            if (!translator.TryAddSection(section, labels)) return false;

            if (!mandatorySections.Contains(section) && !optionalSections.Contains(section)) optionalSections.Add(section);
            return true;
        }

        /// <summary>
        /// Removes an optional section from memory.
        /// Returns <c>false</c> if the section is mandatory, does not exist, or not initialized.
        /// </summary>
        /// <param name="section">Section name to unload.</param>
        public bool TryRemoveSection(string section) {
            if (translator == null) {
                Debug.LogError("Localizer is not initialized.");
                return false;
            }

            if (mandatorySections.Contains(section)) {
                Debug.LogError($"Section '{section}' is mandatory and cannot be removed.");
                return false;
            }

            optionalSections.Remove(section);
            return translator.TryRemoveSection(section);
        }

        /// <summary>
        /// Switches the active language by reloading the mandatory and optional sections for <paramref name="newLanguage"/>.
        /// Returns <c>false</c>, keeping the current language, if validation fails, a mandatory section is missing, or
        /// no files are found. A missing optional section is skipped but returns with a language that provides it.
        /// </summary>
        /// <param name="newLanguage">The language to switch to. Must not be <see cref="LanguageType.None"/> or the current language.</param>
        public async Task<bool> TryChangeLanguageAsync(LanguageType newLanguage) {
            if (sectionLoader == null) {
                Debug.LogError("Localizer file handler is not available. Check the selected File Handling Type.");
                return false;
            }

            if (newLanguage == LanguageType.None) {
                Debug.LogError($"Language '{newLanguage}' is not valid.");
                return false;
            }

            if (newLanguage == language) {
                Debug.LogError($"Language '{newLanguage}' is already set.");
                return false;
            }

            var translations = await GetTranslationsAsync(newLanguage, mandatorySections);
            if (!HasMandatorySections(translations, newLanguage)) return false;

            // Copied because sections may be added or removed while the files load.
            var optionalTranslations = await GetTranslationsAsync(newLanguage, new List<string>(optionalSections));
            foreach (var (section, labels) in optionalTranslations)
                translations[section] = labels;

            if (translations.Count == 0) {
                Debug.LogError($"No translations found for language '{newLanguage}'.");
                return false;
            }

            language = newLanguage;
            translator.SetTranslations(translations);
            return true;
        }
        #endregion

        #region Auxiliar functions
        private async Task<Dictionary<string, Dictionary<string, string>>> GetTranslationsAsync(LanguageType language, IReadOnlyCollection<string> sections) {
            var translations = new Dictionary<string, Dictionary<string, string>>();
            foreach (var section in sections) {
                var labels = await sectionLoader.LoadSectionLabelsAsync(language, section);
                if (labels != null) translations[section] = labels;
            }

            return translations;
        }

        private bool HasMandatorySections(Dictionary<string, Dictionary<string, string>> translations, LanguageType language) {
            foreach (var section in mandatorySections)
                if (!translations.ContainsKey(section)) {
                    Debug.LogError($"Mandatory section '{section}' is not available for language '{language}'.");
                    return false;
                }

            return true;
        }
        #endregion
    }
}
