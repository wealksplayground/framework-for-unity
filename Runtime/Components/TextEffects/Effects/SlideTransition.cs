using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class SlideTransition : ICharEffect {
        // Private variables
        private readonly Vector3 origin;

        public SlideTransition(Vector2 origin) {
            this.origin = origin;
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            // Squared so that the character slows down as it reaches its place
            var remaining = 1f - context.Progress;
            state.Offset += origin * (context.FontSize * remaining * remaining);
            state.Color.a = (byte)(state.Color.a * context.Progress);
        }
        #endregion
    }
}
