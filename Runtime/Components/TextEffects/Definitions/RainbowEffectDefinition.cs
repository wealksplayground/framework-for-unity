using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>Defines the <c>rainbow</c> effect, which cycles the hue and keeps the original opacity.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Rainbow", fileName = "RainbowEffect")]
    public sealed class RainbowEffectDefinition : TextEffectDefinition {
        private const string SPEED_PARAMETER = "speed";
        private const string SPREAD_PARAMETER = "spread";
        private const string SATURATION_PARAMETER = "sat";
        private const string VALUE_PARAMETER = "val";
        private static readonly string[] PARAMETER_NAMES = { SPEED_PARAMETER, SPREAD_PARAMETER, SATURATION_PARAMETER, VALUE_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "rainbow";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;

        // Editor variables
        [SerializeField]
        [Tooltip("Whole colour cycles per second.")]
        private float speed = 0.5f;
        [SerializeField]
        [Tooltip("Fraction of a cycle between two consecutive characters.")]
        private float spread = 0.05f;
        [SerializeField]
        [Range(0f, 1f)]
        private float saturation = 0.8f;
        [SerializeField]
        [Range(0f, 1f)]
        private float value = 1f;

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new RainbowEffect(
                parameters.Get(SPEED_PARAMETER, speed),
                parameters.Get(SPREAD_PARAMETER, spread),
                parameters.Get(SATURATION_PARAMETER, saturation),
                parameters.Get(VALUE_PARAMETER, value));
        }
        #endregion
    }
}
