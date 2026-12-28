using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>Defines the <c>wave</c> tag, which moves the characters up and down in a sine wave.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Wave", fileName = "WaveEffect")]
    public sealed class WaveEffectDefinition : TextEffectDefinition {
        private const string FREQUENCY_PARAMETER = "freq";
        private const string AMPLITUDE_PARAMETER = "amp";
        private const string PHASE_PARAMETER = "phase";
        private static readonly string[] PARAMETER_NAMES = { FREQUENCY_PARAMETER, AMPLITUDE_PARAMETER, PHASE_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "wave";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;
        /// <inheritdoc/>
        public override bool IsMotion => true;

        // Editor variables
        [SerializeField]
        [Tooltip("Cycles per second.")]
        private float frequency = 1f;
        [SerializeField]
        [Tooltip("Height of the wave, in em.")]
        private float amplitude = 0.1f;
        [SerializeField]
        [Tooltip("Fraction of a cycle between two consecutive characters.")]
        private float phase = 0.1f;

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new WaveEffect(
                parameters.Get(FREQUENCY_PARAMETER, frequency),
                parameters.Get(AMPLITUDE_PARAMETER, amplitude),
                parameters.Get(PHASE_PARAMETER, phase));
        }
        #endregion
    }
}
