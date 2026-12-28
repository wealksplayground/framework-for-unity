using UnityEngine;
using UnityEngine.EventSystems;
using Framework = WealksPlayground.Architecture.SignalHub.Runtime;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Raises or clears the alarm when it is clicked, without knowing who reacts to it.</summary>
    public class AlarmLever : MonoBehaviour, IPointerClickHandler {
        // Editor variables
        [SerializeField]
        private Transform handle;
        [SerializeField]
        private float pulledAngle;

        // Private variables
        private bool isRaised;

        #region Unity methods
        private void Awake() {
            Framework.SignalHub.TryRegister(AlarmSignals.Raised);
            Framework.SignalHub.TryRegister(AlarmSignals.Cleared);
        }

        private void Update() {
            var rotation = Quaternion.Euler(isRaised ? pulledAngle : -pulledAngle, 0f, 0f);
            handle.localRotation = Quaternion.RotateTowards(handle.localRotation, rotation, 360f * Time.deltaTime);
        }

        private void OnDestroy() {
            Framework.SignalHub.TryUnregister(AlarmSignals.Raised);
            Framework.SignalHub.TryUnregister(AlarmSignals.Cleared);
        }
        #endregion

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            isRaised = !isRaised;
            Framework.SignalHub.TryNotify(isRaised ? AlarmSignals.Raised : AlarmSignals.Cleared);
        }
        #endregion
    }
}
