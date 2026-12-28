using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Oscillates the local position around its base value following a sine wave.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Oscillating/SinusoidalPosition")]
    public sealed class SinusoidalPosition : SinusoidalTransform {
        // Private variables
        private Vector3 basePosition;

        #region Unity methods
        protected override void Awake() {
            base.Awake();
            basePosition = transform.localPosition;
        }

        private void Update() {
            transform.localPosition = basePosition + CalculateSinAmplitude() * NormalizedDirection;
        }
        #endregion
    }
}
