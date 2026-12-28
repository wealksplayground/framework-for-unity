using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime;

namespace WealksPlayground.Components.Localizer.Runtime.Files {
    /// <summary>
    /// Reads translation sections from <c>StreamingAssets/Localizations/</c>, wrapping a
    /// <see cref="FileHandler"/> for the actual file I/O. Owns the Localizer-specific domain logic: the
    /// storage root, the language-folder layout, and the deserialization of a section into its label table.
    /// </summary>
    internal class LocalizerStore {
        // Private variables
        private readonly FileHandler fileHandler;
        private readonly SerializeHandler serializeHandler;

        internal LocalizerStore(FileHandler fileHandler, SerializeHandler serializeHandler) {
            this.fileHandler = fileHandler;
            this.serializeHandler = serializeHandler;
        }

        #region Public calls
        /// <summary>
        /// Reads and deserializes a section file for the given language.
        /// Returns <c>null</c> if the file does not exist, is empty, or cannot be deserialized.
        /// </summary>
        /// <param name="language">Language whose folder will be searched.</param>
        /// <param name="section">Section name matching the file name without extension.</param>
        public async Task<Dictionary<string, string>> LoadSectionLabelsAsync(LanguageType language, string section) {
            try {
                var sectionPath = GetSectionPath(language, section);
                if (!fileHandler.FileExists(sectionPath)) {
                    Debug.LogWarning($"Section file for '{section}' does not exist.");
                    return null;
                }

                var content = await fileHandler.ReadFileAsync(sectionPath).ConfigureAwait(false);
                if (content == null || content.Length == 0) {
                    Debug.LogError($"Section file for '{section}' is empty.");
                    return null;
                }

                if (!serializeHandler.TryDeserialize<Dictionary<string, string>>(content, out var labels)) {
                    Debug.LogError($"Failed to deserialize section file for '{section}'.");
                    return null;
                }

                return labels;
            }
            catch (Exception ex) { Debug.LogError($"Error loading section labels for '{section}': {ex.Message}"); }
            return null;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Builds the path (without extension) to a section file for the given language.</summary>
        /// <param name="language">Target language.</param>
        /// <param name="section">Section name.</param>
        private static string GetSectionPath(LanguageType language, string section) {
            return Path.Combine(GetLanguageDirectory(language), section);
        }

        /// <summary>Builds the path to the folder that holds the given language's section files.</summary>
        /// <param name="language">Target language.</param>
        private static string GetLanguageDirectory(LanguageType language) {
            return Path.Combine(GetRootPath(), $"{language}");
        }

        /// <summary>Returns the absolute path to the Localizer root directory inside StreamingAssets.</summary>
        private static string GetRootPath() {
            return Path.Combine(Application.streamingAssetsPath, "Localizations");
        }
        #endregion
    }
}
