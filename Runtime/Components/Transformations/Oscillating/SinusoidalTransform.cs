using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>
    /// Base <see cref="MonoBehaviour"/> for sinusoidal oscillations. Computes a sine amplitude along a
    /// normalized direction every frame; concrete components apply it to position, rotation or scale.
    /// </summary>
    public abstract class SinusoidalTransform : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private float speed;
        [SerializeField]
        private float offset;
        [SerializeField]
        private Vector3 direction;
        [SerializeField]
        private bool additiveValue;

        // Private variables
        private float value;
        private Vector3 normalizedDirection;

        // Protected properties
        /// <summary>Normalized oscillation direction, cached at <c>Awake</c>.</summary>
        protected Vector3 NormalizedDirection => normalizedDirection;

        #region Unity methods
        protected virtual void Awake() {
            normalizedDirection = direction.normalized;
            value = 0;
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Advances the internal phase and returns the current sine amplitude scaled by <c>offset</c>.
        /// When <c>additiveValue</c> is enabled the result is remapped to the <c>[0, offset]</c> range.
        /// </summary>
        protected float CalculateSinAmplitude() {
            value += speed * Time.deltaTime;
            if (value >= 360) value -= 360;

            var sinValue = Mathf.Sin(value * Mathf.Deg2Rad);
            return (additiveValue ? (1 + sinValue) / 2 : sinValue) * offset;
        }
        #endregion
    }
}
