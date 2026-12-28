using UnityEngine.Scripting;
using WealksPlayground.Components.Localizer.Runtime.Enums;
using WealksPlayground.Components.Logger.Runtime.Enums;

namespace WealksPlayground.Components.Project.Runtime.POCOs {
    /// <summary>Read-only definition of the project, loaded from <c>StreamingAssets/Project/</c>.</summary>
    public struct ProjectData {
        /// <summary>Display name of the project.</summary>
        [Preserve]
        public string Name { get; set; }
        /// <summary>Version of the project.</summary>
        [Preserve]
        public string Version { get; set; }
        /// <summary>Language that the user preferences start with.</summary>
        [Preserve]
        public LanguageType DefaultLanguage { get; set; }
        /// <summary>Languages that the project includes.</summary>
        [Preserve]
        public LanguageType[] IncludedLanguages { get; set; }
        /// <summary>Minimum log level configured for the project.</summary>
        [Preserve]
        public LogLevelType MinimumLogLevel { get; set; }
    }
}
