using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Oscillates the local rotation around its base value following a sine wave.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Oscillating/SinusoidalRotation")]
    public sealed class SinusoidalRotation : SinusoidalTransform {
        // Private variables
        private Quaternion baseRotation;

        #region Unity methods
        protected override void Awake() {
            base.Awake();
            baseRotation = transform.localRotation;
        }

        private void Update() {
            transform.localRotation = baseRotation * Quaternion.Euler(NormalizedDirection * CalculateSinAmplitude());
        }
        #endregion
    }
}
