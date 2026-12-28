using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Architecture.Blackboard.Runtime;

namespace WealksPlayground.Architecture.Blackboard.Samples {
    /// <summary>Shows the state of the alert on the HUD and with the light of the room.</summary>
    public class AlertDisplay : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private TMP_Text alertText;
        [SerializeField]
        private Light alertLight;

        #region Unity methods
        private void Update() {
            var hasAlert = Framework.Blackboard.TryGet(AlertKeys.LastKnownPosition, out var intruderPosition);
            alertLight.enabled = hasAlert && Mathf.Repeat(Time.time, 0.6f) < 0.4f;
            alertText.text = hasAlert ? $"INTRUDER AT {intruderPosition.x:0}, {intruderPosition.z:0}" : "ALL CLEAR";
        }
        #endregion
    }
}
