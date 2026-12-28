using UnityEngine;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Service implemented by an object of the scene.</summary>
    public class LampService : MonoBehaviour, ILampService {
        // Public properties
        public bool IsOn => lampLight.enabled;

        // Editor variables
        [SerializeField]
        private Light lampLight;

        #region Public methods
        public void Toggle() {
            lampLight.enabled = !lampLight.enabled;
        }
        #endregion
    }
}
