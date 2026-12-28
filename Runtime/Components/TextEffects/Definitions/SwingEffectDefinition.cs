using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>Defines the <c>swing</c> effect, which tilts the characters from side to side.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Swing", fileName = "SwingEffect")]
    public sealed class SwingEffectDefinition : TextEffectDefinition {
        private const string FREQUENCY_PARAMETER = "freq";
        private const string ANGLE_PARAMETER = "angle";
        private const string PHASE_PARAMETER = "phase";
        private static readonly string[] PARAMETER_NAMES = { FREQUENCY_PARAMETER, ANGLE_PARAMETER, PHASE_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "swing";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;
        /// <inheritdoc/>
        public override bool IsMotion => true;

        // Editor variables
        [SerializeField]
        [Tooltip("Cycles per second.")]
        private float frequency = 1f;
        [SerializeField]
        [Tooltip("Maximum tilt to each side, in degrees.")]
        private float angle = 10f;
        [SerializeField]
        [Tooltip("Fraction of a cycle between two consecutive characters.")]
        private float phase = 0.1f;

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new SwingEffect(
                parameters.Get(FREQUENCY_PARAMETER, frequency),
                parameters.Get(ANGLE_PARAMETER, angle),
                parameters.Get(PHASE_PARAMETER, phase));
        }
        #endregion
    }
}
