using System;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>Defines the <c>fade</c> preset, which changes the opacity of the characters.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Fade transition", fileName = "FadeTransition")]
    public sealed class FadeTransitionDefinition : TextTransitionDefinition {
        /// <inheritdoc/>
        public override string Tag => "fade";
        /// <inheritdoc/>
        public override string[] ParameterNames => Array.Empty<string>();

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new FadeTransition();
        }
        #endregion
    }
}
