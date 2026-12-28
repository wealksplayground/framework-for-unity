using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class SwingEffect : ICharEffect {
        private const float RADIANS_PER_CYCLE = 2f * Mathf.PI;

        // Private variables
        private readonly float frequency;
        private readonly float angle;
        private readonly float phase;

        public SwingEffect(float frequency, float angle, float phase) {
            this.frequency = frequency;
            this.angle = angle;
            this.phase = phase;
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            // The phase is subtracted so that the movement travels in the reading direction, like the wave
            var cycles = frequency * context.Time - phase * context.Index;
            state.Rotation += Mathf.Sin(cycles * RADIANS_PER_CYCLE) * angle;
        }
        #endregion
    }
}
