using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class PulseEffect : ICharEffect {
        private const float RADIANS_PER_CYCLE = 2f * Mathf.PI;

        // Private variables
        private readonly float frequency;
        private readonly float minimum;
        private readonly float maximum;

        public PulseEffect(float frequency, float minimum, float maximum) {
            this.frequency = frequency;
            this.minimum = minimum;
            this.maximum = maximum;
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            var oscillation = Mathf.Sin(frequency * context.Time * RADIANS_PER_CYCLE) * 0.5f + 0.5f;
            state.Scale *= Mathf.Lerp(minimum, maximum, oscillation);
        }
        #endregion
    }
}
