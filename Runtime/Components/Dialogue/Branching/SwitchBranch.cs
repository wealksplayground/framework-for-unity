using System;
using System.Collections.Generic;
using WealksPlayground.Components.Dialogue.Runtime.Conditional;

namespace WealksPlayground.Components.Dialogue.Runtime.Branching {
    /// <summary>
    /// Branch that routes to a case entry by an integer key, falling back to a default entry when the key
    /// matches no case. Mirrors the conditional branch node: user cases plus its default output.
    /// </summary>
    /// <typeparam name="T">Reference type the branch resolves to.</typeparam>
    public class SwitchBranch<T> : Branch<T> where T : class {
        // Private variables
        private readonly Func<int> condition;
        private readonly Dictionary<int, ConditionalEntry<T>> cases;
        private readonly ConditionalEntry<T> defaultCase;

        public SwitchBranch(string name, Func<int> condition, Dictionary<int, ConditionalEntry<T>> cases, ConditionalEntry<T> defaultCase = null) : base(name) {
            this.condition = condition;
            this.cases = cases;
            this.defaultCase = defaultCase;
        }

        protected override T GetValue() {
            var caseKey = condition();
            if (cases.TryGetValue(caseKey, out var entry)) return entry?.Value;

            return defaultCase?.Value;
        }
    }
}
