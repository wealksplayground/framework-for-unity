using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>
    /// Defines the <c>slide</c> preset, which fades the characters while they move into place from one side.
    /// When leaving, they go to that same side.
    /// </summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Slide transition", fileName = "SlideTransition")]
    public sealed class SlideTransitionDefinition : TextTransitionDefinition {
        private const string HORIZONTAL_PARAMETER = "x";
        private const string VERTICAL_PARAMETER = "y";
        private static readonly string[] PARAMETER_NAMES = { HORIZONTAL_PARAMETER, VERTICAL_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "slide";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;
        /// <inheritdoc/>
        public override bool IsMotion => true;

        // Editor variables
        [SerializeField]
        [Tooltip("Where the characters come from, measured from their place in em.")]
        private Vector2 origin = new Vector2(-1f, 0f);

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new SlideTransition(new Vector2(parameters.Get(HORIZONTAL_PARAMETER, origin.x), parameters.Get(VERTICAL_PARAMETER, origin.y)));
        }
        #endregion
    }
}
