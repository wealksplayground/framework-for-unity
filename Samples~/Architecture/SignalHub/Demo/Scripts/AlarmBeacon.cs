using UnityEngine;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Beacon that blinks while the alarm is raised.</summary>
    public class AlarmBeacon : AlarmListener {
        // Editor variables
        [SerializeField]
        private Light beaconLight;

        #region Unity methods
        private void Update() {
            beaconLight.enabled = IsAlarmRaised && Mathf.Repeat(Time.time, 0.6f) < 0.35f;
        }
        #endregion
    }
}
