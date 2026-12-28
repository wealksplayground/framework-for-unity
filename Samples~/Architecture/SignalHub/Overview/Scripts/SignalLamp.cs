using UnityEngine;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Lamp that flashes each time that a signal reaches it.</summary>
    public class SignalLamp : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Light lampLight;
        [SerializeField]
        private float flashIntensity;

        #region Unity methods
        private void Update() {
            lampLight.intensity = Mathf.MoveTowards(lampLight.intensity, 0f, flashIntensity * Time.deltaTime);
        }
        #endregion

        #region Public methods
        public void Flash() {
            lampLight.intensity = flashIntensity;
        }
        #endregion
    }
}
