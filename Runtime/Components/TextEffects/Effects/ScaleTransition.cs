using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class ScaleTransition : ICharEffect {
        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            state.Scale *= context.Progress;
        }
        #endregion
    }
}
