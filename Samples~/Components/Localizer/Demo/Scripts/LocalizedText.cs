using TMPro;
using UnityEngine;

namespace WealksPlayground.Components.Localizer.Samples {
    /// <summary>Text of the menu that takes its content from a label.</summary>
    [RequireComponent(typeof(TMP_Text))]
    public class LocalizedText : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private string section;
        [SerializeField]
        private string label;

        #region Public methods
        public void Refresh(Runtime.Localizer localizer) {
            GetComponent<TMP_Text>().text = localizer.GetLabel(section, label);
        }
        #endregion
    }
}
