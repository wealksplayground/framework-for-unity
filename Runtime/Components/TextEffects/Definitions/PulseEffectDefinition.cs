using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>Defines the <c>pulse</c> effect, which makes the characters grow and shrink.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Pulse", fileName = "PulseEffect")]
    public sealed class PulseEffectDefinition : TextEffectDefinition {
        private const string FREQUENCY_PARAMETER = "freq";
        private const string MINIMUM_PARAMETER = "min";
        private const string MAXIMUM_PARAMETER = "max";
        private static readonly string[] PARAMETER_NAMES = { FREQUENCY_PARAMETER, MINIMUM_PARAMETER, MAXIMUM_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "pulse";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;
        /// <inheritdoc/>
        public override bool IsMotion => true;

        // Editor variables
        [SerializeField]
        [Tooltip("Oscillations per second.")]
        private float frequency = 1f;
        [SerializeField]
        [Tooltip("Smallest scale.")]
        private float minimum = 0.9f;
        [SerializeField]
        [Tooltip("Largest scale.")]
        private float maximum = 1.1f;

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new PulseEffect(
                parameters.Get(FREQUENCY_PARAMETER, frequency),
                parameters.Get(MINIMUM_PARAMETER, minimum),
                parameters.Get(MAXIMUM_PARAMETER, maximum));
        }
        #endregion
    }
}
