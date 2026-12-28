using System;
using UnityEngine;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Integer {
    /// <summary>
    /// Speed-based MoveTowards interpolation for <see cref="int"/> values.
    /// Internally operates on a float accumulator so progress is preserved across frames even when the
    /// per-frame step is below one unit; each step returns the accumulated value rounded to the nearest integer.
    /// </summary>
    internal class IntMoveTowardsInterpolation : Interpolation<int> {
        /// <summary>
        /// Returns <see langword="true"/> when the distance between the current value and target
        /// falls within the configured threshold.
        /// </summary>
        public override bool IsCompleted => Mathf.Abs(currentValue - target) <= speedConfig.Threshold;
        
        // Protected properties
        protected override int FinalValue => target;

        // Private variables
        private readonly SpeedInterpolationConfiguration speedConfig;
        private readonly int target;
        private float currentValue;

        /// <summary>Initializes with from/to values and speed configuration. Throws if speedConfig is null or Speed &lt;= 0.</summary>
        /// <param name="from">Starting value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="speedConfig">Speed and threshold configuration.</param>
        /// <param name="configuration">Shared configuration.</param>
        /// <exception cref="ArgumentNullException">Thrown when speedConfig is null.</exception>
        /// <exception cref="ArgumentException">Thrown when speedConfig.Speed is not greater than zero.</exception>
        internal IntMoveTowardsInterpolation(int from, int to, SpeedInterpolationConfiguration speedConfig, InterpolationConfiguration<int> configuration) : base(configuration) {
            if (speedConfig == null)
                throw new ArgumentNullException(nameof(speedConfig));
            if (speedConfig.Speed <= 0)
                throw new ArgumentException("Speed must be greater than zero.", nameof(speedConfig));

            this.speedConfig = speedConfig;
            target = to;
            currentValue = from;
        }

        /// <summary>
        /// Advances the float accumulator towards the target by speed * deltaTime and returns
        /// the result rounded to the nearest integer.
        /// </summary>
        protected override int Evaluate(float deltaTime) {
            currentValue = Mathf.MoveTowards(currentValue, target, speedConfig.Speed * deltaTime);
            return Mathf.RoundToInt(currentValue);
        }
    }
}
