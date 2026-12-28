using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Effects {
    internal sealed class ShakeEffect : ICharEffect {
        // Private variables
        private readonly float frequency;
        private readonly float amplitude;

        public ShakeEffect(float frequency, float amplitude) {
            this.frequency = frequency;
            this.amplitude = amplitude;
        }

        #region Public methods
        public void Apply(ref CharState state, in CharContext context) {
            var step = Mathf.FloorToInt(context.Time * frequency);
            var hash = Scramble(unchecked((uint)(context.Index * 73856093) ^ (uint)(step * 19349663)));
            var distance = amplitude * context.FontSize;

            state.Offset.x += ToSignedUnit(hash & 0xFFFF) * distance;
            state.Offset.y += ToSignedUnit(hash >> 16) * distance;
        }
        #endregion

        #region Auxiliar functions
        // A hash and not a random generator: the same character trembles the same way at the same time, at any
        // frame rate and also when the mesh is generated twice in a frame
        private static uint Scramble(uint value) {
            unchecked {
                value = (value ^ (value >> 16)) * 0x7FEB352D;
                value = (value ^ (value >> 15)) * 0x846CA68B;
                return value ^ (value >> 16);
            }
        }

        private static float ToSignedUnit(uint value) {
            return value / 65535f * 2f - 1f;
        }
        #endregion
    }
}
