using System;
using UnityEngine;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Float {
    /// <summary>Smoothly damps a float towards a target using Mathf.SmoothDamp.</summary>
    internal class FloatSmoothDampInterpolation : Interpolation<float> {
        // Public properties
        /// <summary>True when the absolute difference between currentValue and target is within the configured threshold.</summary>
        public override bool IsCompleted => Mathf.Abs(currentValue - target) <= smoothDampConfig.Threshold;

        // Protected properties
        protected override float FinalValue => target;

        // Private variables
        private readonly SmoothDampInterpolationConfiguration smoothDampConfig;
        private readonly float target;
        private float currentVelocity;
        private float currentValue;

        internal FloatSmoothDampInterpolation(float from, float to, SmoothDampInterpolationConfiguration smoothDampConfig, InterpolationConfiguration<float> configuration) : base(configuration) {
            this.smoothDampConfig = smoothDampConfig ?? throw new ArgumentNullException(nameof(smoothDampConfig));
            target = to;
            currentValue = from;
        }

        /// <summary>Mathf.SmoothDamp.</summary>
        protected override float Evaluate(float deltaTime) {
            currentValue = Mathf.SmoothDamp(currentValue, target, ref currentVelocity, smoothDampConfig.SmoothTime, smoothDampConfig.MaxSpeed, deltaTime);
            return currentValue;
        }
    }
}
