using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Rendering {
    internal readonly struct ActiveEffect {
        public EffectRange Range { get; }
        public ICharEffect Effect { get; }

        public ActiveEffect(EffectRange range, ICharEffect effect) {
            Range = range;
            Effect = effect;
        }
    }
}
