using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>Defines the <c>shake</c> effect, which trembles each character on its own.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Shake", fileName = "ShakeEffect")]
    public sealed class ShakeEffectDefinition : TextEffectDefinition {
        private const string FREQUENCY_PARAMETER = "freq";
        private const string AMPLITUDE_PARAMETER = "amp";
        private static readonly string[] PARAMETER_NAMES = { FREQUENCY_PARAMETER, AMPLITUDE_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "shake";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;
        /// <inheritdoc/>
        public override bool IsMotion => true;

        // Editor variables
        [SerializeField]
        [Tooltip("Changes of position per second.")]
        private float frequency = 20f;
        [SerializeField]
        [Tooltip("Maximum displacement on each axis, in em.")]
        private float amplitude = 0.05f;

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new ShakeEffect(parameters.Get(FREQUENCY_PARAMETER, frequency), parameters.Get(AMPLITUDE_PARAMETER, amplitude));
        }
        #endregion
    }
}
