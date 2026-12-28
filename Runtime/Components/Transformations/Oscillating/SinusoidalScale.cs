using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Oscillates the local scale around its base value following a sine wave.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Oscillating/SinusoidalScale")]
    public sealed class SinusoidalScale : SinusoidalTransform {
        // Private variables
        private Vector3 baseScale;

        #region Unity methods
        protected override void Awake() {
            base.Awake();
            baseScale = transform.localScale;
        }

        private void Update() {
            transform.localScale = baseScale + CalculateSinAmplitude() * NormalizedDirection;
        }
        #endregion
    }
}
