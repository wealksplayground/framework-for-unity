using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class WaveEffect : ICharEffect {
        private const float RADIANS_PER_CYCLE = 2f * Mathf.PI;

        // Private variables
        private readonly float frequency;
        private readonly float amplitude;
        private readonly float phase;

        public WaveEffect(float frequency, float amplitude, float phase) {
            this.frequency = frequency;
            this.amplitude = amplitude;
            this.phase = phase;
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            // The phase is subtracted so that the wave travels in the reading direction
            var cycles = frequency * context.Time - phase * context.Index;
            state.Offset.y += Mathf.Sin(cycles * RADIANS_PER_CYCLE) * amplitude * context.FontSize;
        }
        #endregion
    }
}
