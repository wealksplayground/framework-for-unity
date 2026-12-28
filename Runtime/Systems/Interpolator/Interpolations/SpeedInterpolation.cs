using System;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations {
    /// <summary>
    /// Interpolation that advances at a constant speed and completes when the distance to the target
    /// falls below the threshold.
    /// </summary>
    /// <typeparam name="T">The interpolated value type.</typeparam>
	internal abstract class SpeedInterpolation<T> : StatefulInterpolation<T> {
        // Public properties
        /// <summary>True when the remaining distance falls below the configured threshold.</summary>
        public override bool IsCompleted => distance <= speedConfig.Threshold;

        // Private variables
        private readonly SpeedInterpolationConfiguration speedConfig;
        private float distance;

        /// <summary>Initializes with from/to values and speed configuration. Throws if speedConfig is null or Speed &lt;= 0.</summary>
        /// <param name="from">Starting value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="speedConfig">Speed and threshold configuration.</param>
        /// <param name="configuration">Shared configuration.</param>
        /// <exception cref="ArgumentNullException">Thrown when speedConfig is null.</exception>
        /// <exception cref="ArgumentException">Thrown when speedConfig.Speed is not greater than zero.</exception>
        public SpeedInterpolation(T from, T to, SpeedInterpolationConfiguration speedConfig, InterpolationConfiguration<T> configuration) : base(from, to, configuration) {
            if (speedConfig == null)
                throw new ArgumentNullException(nameof(speedConfig));
            if (speedConfig.Speed <= 0)
                throw new ArgumentException("Speed must be greater than zero.", nameof(speedConfig));

            this.speedConfig = speedConfig;
            distance = CalculateDistance(from, to);
        }

        /// <summary>Steps towards the target by speed * deltaTime and updates the remaining distance.</summary>
        /// <param name="from">Current value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="deltaTime">Delta time in seconds.</param>
        protected override T Evaluate(T from, T to, float deltaTime) {
            var value = Interpolate(from, to, speedConfig.Speed * deltaTime);
            distance = CalculateDistance(value, to);
            SetFrom(value);

            return value;
        }

        /// <summary>Advances from towards to by step v.</summary>
        /// <param name="from">Current value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="v">Step size (speed * deltaTime).</param>
        protected abstract T Interpolate(T from, T to, float v);

        /// <summary>Returns the remaining distance between current and target.</summary>
        /// <param name="current">Current value.</param>
        /// <param name="target">Target value.</param>
        protected abstract float CalculateDistance(T current, T target);
    }
}
