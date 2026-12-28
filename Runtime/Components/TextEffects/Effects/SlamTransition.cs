using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class SlamTransition : ICharEffect {
        // Progress at which the character hits its place. The rest of the time is the rebound
        private const float IMPACT = 0.6f;

        // Private variables
        private readonly float initialScale;
        private readonly float rebound;
        private readonly bool isBlock;

        public SlamTransition(float initialScale, float rebound, bool isBlock) {
            this.initialScale = initialScale;
            this.rebound = rebound;
            this.isBlock = isBlock;
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            var scale = GetScale(context.Progress);

            state.Scale *= scale;
            // Moving the characters away from the centre as they grow makes the whole text scale as one piece
            if (isBlock) state.Offset = (context.Position + state.Offset) * scale - context.Position;
            state.Color.a = (byte)(state.Color.a * Mathf.Clamp01(context.Progress / IMPACT));
        }
        #endregion

        #region Auxiliar functions
        private float GetScale(float progress) {
            // Squared so that it gains speed until the impact
            var fall = progress / IMPACT;
            if (fall < 1f) return Mathf.Lerp(initialScale, 1f, fall * fall);

            return 1f - rebound * Mathf.Sin((progress - IMPACT) / (1f - IMPACT) * Mathf.PI);
        }
        #endregion
    }
}
