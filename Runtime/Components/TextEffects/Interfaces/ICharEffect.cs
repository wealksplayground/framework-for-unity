using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Interfaces {
    /// <summary>Effect with its parameters already resolved. It is called once per character and frame, so it must not allocate.</summary>
    public interface ICharEffect {
        /// <summary>Changes the state of a character for the current frame.</summary>
        /// <param name="state">State left by the previous effects.</param>
        /// <param name="context">Data of the character.</param>
        void Apply(ref CharState state, in CharContext context);
    }
}
