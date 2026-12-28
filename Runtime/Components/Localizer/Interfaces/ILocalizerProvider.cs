using System;

namespace WealksPlayground.Components.Localizer.Runtime {
    /// <summary>
    /// Abstraction for components that supply localized text and notify listeners when the active
    /// translations change, so UI elements can bind to a localization source without depending on a
    /// concrete implementation.
    /// </summary>
    public interface ILocalizerProvider {
        /// <summary>Raised when the active translations change and bound text should be refreshed.</summary>
        public event Action OnRefreshTranslation;

        /// <summary><c>true</c> once the provider has loaded its translations and is ready to serve text.</summary>
        public bool IsInitialized { get; }

        /// <summary>Returns the localized text for the given section and label.</summary>
        /// <param name="section">Section name matching the JSON file name without extension.</param>
        /// <param name="label">Key within the section.</param>
        public string GetLocalizedText(string section, string label);
    }
}
