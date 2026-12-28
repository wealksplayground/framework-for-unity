using System;
using UnityEngine;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations {
    /// <summary>
    /// Interpolation that completes after a fixed duration. Supports optional AnimationCurve remapping
    /// of the normalized time.
    /// </summary>
    /// <typeparam name="T">The interpolated value type.</typeparam>
	internal abstract class TimeInterpolation<T> : StatefulInterpolation<T> {
        // Public properties
        /// <summary>True when the elapsed time has reached the configured duration.</summary>
        public override bool IsCompleted => elapsedTime >= timeConfig.Duration;

        // Protected properties
        // A curve can end away from the target, and then the last evaluated value is the final one.
        protected override T FinalValue => isAtTarget ? base.FinalValue : currentValue;

        // Private variables
        private readonly TimeInterpolationConfiguration timeConfig;
        private float elapsedTime;
        private T currentValue;
        private bool isAtTarget;

        /// <summary>Initializes with from/to values and time configuration. Throws if timeConfig is null or Duration &lt;= 0.</summary>
        /// <param name="from">Starting value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="timeConfig">Duration and curve configuration.</param>
        /// <param name="configuration">Shared configuration.</param>
        /// <exception cref="ArgumentNullException">Thrown when timeConfig is null.</exception>
        /// <exception cref="ArgumentException">Thrown when timeConfig.Duration is not greater than zero.</exception>
        protected TimeInterpolation(T from, T to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<T> configuration) : base(from, to, configuration) {
            if (timeConfig == null)
                throw new ArgumentNullException(nameof(timeConfig));
            if (timeConfig.Duration <= 0)
                throw new ArgumentException("Duration must be greater than zero.", nameof(timeConfig));

            this.timeConfig = timeConfig;
            elapsedTime = 0;
        }

        /// <summary>Advances elapsed time, computes normalized t (with optional curve), and delegates to Interpolate.</summary>
        /// <param name="from">Starting value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="deltaTime">Delta time in seconds.</param>
        protected override T Evaluate(T from, T to, float deltaTime) {
            elapsedTime += deltaTime;

            var t = Mathf.Clamp(elapsedTime / timeConfig.Duration, 0f, 1f);
            if (timeConfig.Curve != null) {
                t = timeConfig.Curve.Evaluate(t);
                if (timeConfig.ClampCurveResult) t = Math.Clamp(t, 0f, 1f);
            }

            isAtTarget = Mathf.Approximately(t, 1f);
            currentValue = Interpolate(from, to, t);
            return currentValue;
        }

        /// <summary>Performs the type-specific interpolation at normalized time t.</summary>
        /// <param name="from">Starting value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="t">Normalized time after curve remapping. It can leave [0,1] when the curve overshoots and is not clamped.</param>
        protected abstract T Interpolate(T from, T to, float t);
    }
}
