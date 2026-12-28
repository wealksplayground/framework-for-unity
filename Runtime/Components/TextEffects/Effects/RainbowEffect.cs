using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class RainbowEffect : ICharEffect {
        // Private variables
        private readonly float speed;
        private readonly float spread;
        private readonly float saturation;
        private readonly float value;

        public RainbowEffect(float speed, float spread, float saturation, float value) {
            this.speed = speed;
            this.spread = spread;
            this.saturation = Mathf.Clamp01(saturation);
            this.value = Mathf.Clamp01(value);
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            // The spread is subtracted so that the colours travel in the reading direction, like the wave
            var hue = Mathf.Repeat(speed * context.Time - spread * context.Index, 1f);
            Color32 color = Color.HSVToRGB(hue, saturation, value);

            color.a = state.Color.a;
            state.Color = color;
        }
        #endregion
    }
}
