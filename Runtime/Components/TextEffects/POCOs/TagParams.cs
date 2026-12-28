using System.Collections.Generic;

namespace WealksPlayground.Components.TextEffects.Runtime.POCOs {
    /// <summary>
    /// Numeric parameters written in a tag. It only holds the values that were valid in the text, so each
    /// effect supplies its own default for the rest.
    /// </summary>
    public sealed class TagParams {
        // Private variables
        private readonly Dictionary<string, float> values;

        internal TagParams(Dictionary<string, float> values) {
            this.values = values;
        }

        #region Public methods
        /// <summary>Returns the value of a parameter, or <paramref name="defaultValue"/> when the tag does not set it.</summary>
        /// <param name="name">Parameter name, case-insensitive.</param>
        /// <param name="defaultValue">Value used when the parameter is missing.</param>
        public float Get(string name, float defaultValue) {
            return values.TryGetValue(name, out var value) ? value : defaultValue;
        }

        /// <summary>Gets the value of a parameter and returns whether the tag sets it.</summary>
        /// <param name="name">Parameter name, case-insensitive.</param>
        /// <param name="value">Value written in the tag, or zero when it is missing.</param>
        public bool TryGet(string name, out float value) {
            return values.TryGetValue(name, out value);
        }
        #endregion
    }
}
