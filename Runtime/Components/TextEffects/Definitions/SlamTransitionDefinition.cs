using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>
    /// Defines the <c>slam</c> preset, which drops the text from a larger size and makes it rebound. Without
    /// stagger the whole text falls as one piece; with it, each character falls on its own.
    /// </summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Slam transition", fileName = "SlamTransition")]
    public sealed class SlamTransitionDefinition : TextTransitionDefinition {
        private const string SCALE_PARAMETER = "from";
        private const string REBOUND_PARAMETER = "rebound";
        private static readonly string[] PARAMETER_NAMES = { SCALE_PARAMETER, REBOUND_PARAMETER };

        /// <inheritdoc/>
        public override string Tag => "slam";
        /// <inheritdoc/>
        public override string[] ParameterNames => PARAMETER_NAMES;
        /// <inheritdoc/>
        public override bool IsMotion => true;

        // Editor variables
        [SerializeField]
        [Tooltip("Scale from which the text falls.")]
        private float initialScale = 3f;
        [SerializeField]
        [Tooltip("How much the text shrinks after the impact, as a fraction of its size.")]
        private float rebound = 0.1f;

        /// <summary>Initializes a new instance of the <see cref="SlamTransitionDefinition"/> class.</summary>
        public SlamTransitionDefinition() : base(0.25f, 0f) { }

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            var isBlock = parameters.Get(TransitionTag.STAGGER_PARAMETER, Stagger) <= 0f;
            return new SlamTransition(parameters.Get(SCALE_PARAMETER, initialScale), parameters.Get(REBOUND_PARAMETER, rebound), isBlock);
        }
        #endregion
    }
}
