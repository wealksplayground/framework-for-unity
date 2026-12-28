using System;
using WealksPlayground.Components.Dialogue.Runtime.Conditional;

namespace WealksPlayground.Components.Dialogue.Runtime.Branching {
    public class BoolBranch<T> : Branch<T> where T : class {
        // Private variables
        private readonly Func<bool> condition;
        private readonly ConditionalEntry<T> trueValue;
        private readonly ConditionalEntry<T> falseValue;

        public BoolBranch(string name, Func<bool> condition, ConditionalEntry<T> trueValue, ConditionalEntry<T> falseValue) : base(name) {
            this.condition = condition;
            this.trueValue = trueValue;
            this.falseValue = falseValue;
        }

        protected override T GetValue() {
            var boolCondition = condition();
            return boolCondition ? trueValue?.Value : falseValue?.Value;
        }
    }
}
