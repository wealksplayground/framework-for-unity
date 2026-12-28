using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Definitions;

namespace WealksPlayground.Components.TextEffects.Runtime {
    /// <summary>Settings shared by every animated text of the game.</summary>
    public static class TextEffectSettings {
        /// <summary>
        /// Whether the player prefers less movement. The effects marked with
        /// <see cref="TextEffectDefinition.IsMotion"/> stop and the transitions marked with it become a fade
        /// with the same timing. The texts on screen change at once, without starting again.
        /// </summary>
        public static bool ReducedMotion { get; set; }

        #region Private methods
        // Without domain reload, the value would survive from one Play session to the next one
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSettings() {
            ReducedMotion = false;
        }
        #endregion
    }
}
