using UnityEngine;
using Framework = WealksPlayground.Architecture.SignalHub.Runtime;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Base of the devices that react to the alarm.</summary>
    public abstract class AlarmListener : MonoBehaviour {
        // Public properties
        protected bool IsAlarmRaised { get; private set; }

        #region Unity methods
        private void OnEnable() {
            Framework.SignalHub.TrySubscribe(AlarmSignals.Raised, OnRaised);
            Framework.SignalHub.TrySubscribe(AlarmSignals.Cleared, OnCleared);
        }

        private void OnDisable() {
            Framework.SignalHub.TryUnsubscribe(AlarmSignals.Raised, OnRaised);
            Framework.SignalHub.TryUnsubscribe(AlarmSignals.Cleared, OnCleared);
        }
        #endregion

        #region Private methods
        private void OnRaised() {
            IsAlarmRaised = true;
        }

        private void OnCleared() {
            IsAlarmRaised = false;
        }
        #endregion
    }
}
