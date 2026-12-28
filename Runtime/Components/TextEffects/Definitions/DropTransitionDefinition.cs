using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>
    /// Defines the <c>drop</c> preset, which fades the characters while they fall into place. When leaving they
    /// go back the same way; a negative distance puts the other end below the text.
    /// </summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Drop transition", fileName = "DropTransition")]
    public sealed class DropTransitionDefinition : TextTransitionDefinition {
        private const string DISTANCE_PARAMETER = "dist";
        private static readonly string[] PARAMETER_NAMES = { DISTANCE_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "drop";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;
        /// <inheritdoc/>
        public override bool IsMotion => true;

        // Editor variables
        [SerializeField]
        [Tooltip("Height from which the characters fall, in em.")]
        private float distance = 0.5f;

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new SlideTransition(new Vector2(0f, parameters.Get(DISTANCE_PARAMETER, distance)));
        }
        #endregion
    }
}
