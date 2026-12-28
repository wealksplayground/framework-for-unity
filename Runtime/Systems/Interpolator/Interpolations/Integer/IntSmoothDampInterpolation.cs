using System;
using UnityEngine;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Integer {
    /// <summary>
    /// SmoothDamp interpolation for <see cref="int"/> values.
    /// Internally operates on floats for smooth damping; each step returns the nearest integer.
    /// </summary>
    internal class IntSmoothDampInterpolation : Interpolation<int> {
        /// <summary>
        /// Returns <see langword="true"/> when the distance between the current value and target
        /// falls within the configured threshold.
        /// </summary>
        public override bool IsCompleted => Mathf.Abs(currentValue - target) <= smoothDampConfig.Threshold;

        // Protected properties
        protected override int FinalValue => target;

        // Private variables
        private readonly SmoothDampInterpolationConfiguration smoothDampConfig;
        private readonly int target;
        private float currentVelocity;
        private float currentValue;

        internal IntSmoothDampInterpolation(int from, int to, SmoothDampInterpolationConfiguration smoothDampConfig, InterpolationConfiguration<int> configuration) : base(configuration) {
            this.smoothDampConfig = smoothDampConfig ?? throw new ArgumentNullException(nameof(smoothDampConfig));
            target = to;
            currentValue = from;
        }

        /// <summary>
        /// Advances the smooth damp by <paramref name="deltaTime"/> and returns the result
        /// rounded to the nearest integer.
        /// </summary>
        protected override int Evaluate(float deltaTime) {
            currentValue = Mathf.SmoothDamp(currentValue, target, ref currentVelocity, smoothDampConfig.SmoothTime, smoothDampConfig.MaxSpeed, deltaTime);
            return Mathf.RoundToInt(currentValue);
        }
    }
}
