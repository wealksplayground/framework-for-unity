using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Components.Localizer.Runtime {
    /// <summary>
    /// MonoBehaviour that holds the Inspector configuration and builds the <see cref="Runtime.Localizer"/>
    /// instance it exposes. It keeps no singleton and does not reject duplicates: register the localizer as a
    /// service to share a single one.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Services/Localizer")]
    public sealed class LocalizerComponent : MonoBehaviour {
        /// <summary>The localizer built from this component's configuration.</summary>
        public Localizer Localizer => localizer ??= CreateLocalizer();

        // Editor variables
        [SerializeField]
        private List<string> mandatorySections;
        [SerializeField]
        private FileHandlingType fileHandlingType;
        [SerializeField, HideInInspector]
        private LanguageType[] availableLanguages;

        // Private variables
        private Localizer localizer;

        #region Unity methods
        private void Awake() {
            localizer ??= CreateLocalizer();
        }
        #endregion

        #region Private methods
        private Localizer CreateLocalizer() => new Localizer(mandatorySections, fileHandlingType, availableLanguages);
        #endregion
    }
}
