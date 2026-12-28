using UnityEngine.Scripting;
using WealksPlayground.Components.Localizer.Runtime.Enums;

namespace WealksPlayground.Components.Project.Runtime.POCOs {
    /// <summary>Preferences of the user, saved in <c>persistentDataPath/Project/</c>.</summary>
    public struct UserData {
        /// <summary>Language that the user has selected.</summary>
        [Preserve]
        public LanguageType SelectedLanguage { get; set; }
    }
}
