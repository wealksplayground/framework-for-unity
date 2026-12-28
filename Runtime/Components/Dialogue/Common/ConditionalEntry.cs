using System;
using WealksPlayground.Components.Dialogue.Runtime.Branching;

namespace WealksPlayground.Components.Dialogue.Runtime.Conditional {
    /// <summary>
    /// A value that may be fixed, produced lazily, or decided by a branch. Resolution order on access:
    /// a branch takes precedence, then a lazy producer, then the fixed value. The lazy producer breaks
    /// construction cycles in the dialogue graph, so forward links are resolved only when first read.
    /// </summary>
    /// <typeparam name="T">Reference type the entry resolves to.</typeparam>
    public class ConditionalEntry<T> where T : class {
        // Public properties
        /// <summary>The resolved value, computed on each access from the branch, producer, or fixed value.</summary>
        public T Value => GetValue();

        internal bool IsConditional => conditional != null;

        // Private variables
        private readonly T value;
        private readonly Func<T> producer;
        private readonly Branch<T> conditional;

        internal ConditionalEntry(T value, Branch<T> conditional = null) {
            this.value = value;
            this.conditional = conditional;
        }

        internal ConditionalEntry(Func<T> producer) {
            this.producer = producer;
        }

        #region Private methods
        private T GetValue() {
            if (conditional != null) return conditional.Value;
            if (producer != null) return producer();

            return value;
        }
        #endregion
    }
}
