using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;
using WealksPlayground.Components.TextEffects.Runtime.Timing;

namespace WealksPlayground.Components.TextEffects.Runtime.Rendering {
    // The default value is an instantaneous transition without effect
    internal readonly struct ActiveTransition {
        public TransitionTiming Timing { get; }

        // Private variables
        private readonly ICharEffect effect;

        public ActiveTransition(ICharEffect effect, TransitionTiming timing) {
            this.effect = effect;
            Timing = timing;
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            if (effect != null && context.Progress < 1f) effect.Apply(ref state, context);
        }
        #endregion
    }
}
