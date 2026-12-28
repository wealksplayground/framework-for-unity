using TMPro;
using UnityEngine;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Shows the state of the alarm on the HUD.</summary>
    public class AlarmDisplay : AlarmListener {
        // Editor variables
        [SerializeField]
        private TMP_Text alarmText;

        #region Unity methods
        private void Update() {
            alarmText.text = IsAlarmRaised ? "LOCKDOWN" : "ALL CLEAR";
        }
        #endregion
    }
}
