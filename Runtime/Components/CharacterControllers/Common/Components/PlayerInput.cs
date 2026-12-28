using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Common.Enums;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Components {
    /// <summary>
    /// Sanitizes raw 2D input for a character controller: discards values below a magnitude threshold
    /// (dead zone) and reshapes the remaining input according to an <see cref="InputNormalizationType"/> policy.
    /// </summary>
    public class PlayerInput {
        // Private variables
        private readonly float inputThreshold;
        private readonly InputNormalizationType normalization;
        private Vector2 input;

        /// <summary>Initializes a new instance of the <see cref="PlayerInput"/> class.</summary>
        /// <param name="inputThreshold">Minimum input magnitude below which the input is treated as zero (dead zone).</param>
        /// <param name="normalization">Normalization policy applied to input that passes the threshold.</param>
        public PlayerInput(float inputThreshold, InputNormalizationType normalization) {
            this.inputThreshold = inputThreshold;
            this.normalization = normalization;
            input = Vector2.zero;
        }

        #region Public calls
        /// <summary>
        /// Stores the given input after applying the dead zone and the configured normalization.
        /// Input whose magnitude is below the threshold is stored as <see cref="Vector2.zero"/>.
        /// </summary>
        /// <param name="input">Raw input value, typically read from the input system.</param>
        public void SetInput(Vector2 input) {
            if (input.magnitude < inputThreshold) {
                this.input = Vector2.zero;
                return;
            }

            switch (normalization) {
                case InputNormalizationType.None:
                    this.input = input;
                    break;
                case InputNormalizationType.Linear:
                    this.input = new Vector2(Mathf.Clamp(input.x, -1f, 1f), Mathf.Clamp(input.y, -1f, 1f));
                    break;
                case InputNormalizationType.Radial:
                    this.input = Vector2.ClampMagnitude(input, 1f);
                    break;
            }
        }

        /// <summary>Returns the last sanitized input value.</summary>
        /// <returns>The processed input, or <see cref="Vector2.zero"/> when the last input was below the threshold.</returns>
        public Vector2 GetInput() {
            return input;
        }
        #endregion
    }
}
