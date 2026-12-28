using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Components.Localizer.Runtime.Helpers {
    /// <summary>Manages the in-memory translation table (<c>section → label → text</c>) and provides fast label lookups.</summary>
    internal class Translator {
        /// <summary>Names of all sections currently loaded in memory.</summary>
        public IReadOnlyCollection<string> Sections => translations.Keys;

        // Private variables
        private Dictionary<string, Dictionary<string, string>> translations;

        /// <summary>Initializes the translator with an existing set of translations.</summary>
        /// <param name="translations">Initial translation table.</param>
        public Translator(Dictionary<string, Dictionary<string, string>> translations) {
            this.translations = translations;
        }

        #region Public calls
        /// <summary>Replaces the entire translation table. Used when switching the active language.</summary>
        /// <param name="translations">New translation table.</param>
        public void SetTranslations(Dictionary<string, Dictionary<string, string>> translations) {
            this.translations = translations;
        }

        /// <summary>
        /// Returns the localized text for the given key.
        /// Returns <c>[section.label]</c> if the section or label is not found.
        /// </summary>
        /// <param name="section">Name of the translation section.</param>
        /// <param name="label">Key within the section.</param>
        public string GetLabel(string section, string label) {
            if (!translations.TryGetValue(section, out var labels)) {
                Debug.LogWarning($"Section '{section}' not found.");
                return $"[{section}.{label}]";
            }

            if (!labels.TryGetValue(label, out var value)) {
                Debug.LogWarning($"Label '{label}' not found in section '{section}'.");
                return $"[{section}.{label}]";
            }

            return value;
        }

        /// <summary>Adds a new section to the in-memory table. Returns <c>false</c> if it already exists.</summary>
        /// <param name="section">Section name.</param>
        /// <param name="labels">Label-to-text dictionary for the section.</param>
        public bool TryAddSection(string section, Dictionary<string, string> labels) {
            if (translations.ContainsKey(section)) {
                Debug.LogError($"Section '{section}' already exists.");
                return false;
            }

            translations[section] = labels;
            return true;
        }

        /// <summary>Removes a section from the in-memory table. Returns <c>false</c> if it does not exist.</summary>
        /// <param name="section">Section name to remove.</param>
        public bool TryRemoveSection(string section) {
            if (!translations.ContainsKey(section)) {
                Debug.LogError($"Section '{section}' does not exist.");
                return false;
            }

            translations.Remove(section);
            return true;
        }
        #endregion
    }
}
