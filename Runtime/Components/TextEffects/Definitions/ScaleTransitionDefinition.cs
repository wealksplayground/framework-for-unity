using System;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>Defines the <c>scale</c> preset, which grows the characters from their centre.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Scale transition", fileName = "ScaleTransition")]
    public sealed class ScaleTransitionDefinition : TextTransitionDefinition {
        /// <inheritdoc/>
        public override string Tag => "scale";
        /// <inheritdoc/>
        public override string[] ParameterNames => Array.Empty<string>();
        /// <inheritdoc/>
        public override bool IsMotion => true;

        #region Public methods
        /// <inheritdoc/>
        public override ICharEffect Create(TagParams parameters) {
            return new ScaleTransition();
        }
        #endregion
    }
}
