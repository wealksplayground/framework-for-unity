using System;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector2 {
    /// <summary>Smoothly damps a Vector2 towards a target using Vector2.SmoothDamp.</summary>
    internal class Vector2SmoothDampInterpolation : Interpolation<UnityEngine.Vector2> {
        // Public properties
        /// <summary>True when the distance between currentValue and target is within the configured threshold.</summary>
        public override bool IsCompleted => UnityEngine.Vector2.Distance(currentValue, target) <= smoothDampConfig.Threshold;

        // Protected properties
        protected override UnityEngine.Vector2 FinalValue => target;

        // Private variables
        private readonly SmoothDampInterpolationConfiguration smoothDampConfig;
        private readonly UnityEngine.Vector2 target;
        private UnityEngine.Vector2 currentVelocity;
        private UnityEngine.Vector2 currentValue;

        internal Vector2SmoothDampInterpolation(UnityEngine.Vector2 from, UnityEngine.Vector2 to, SmoothDampInterpolationConfiguration smoothDampConfig, InterpolationConfiguration<UnityEngine.Vector2> configuration) : base(configuration) {
            this.smoothDampConfig = smoothDampConfig ?? throw new ArgumentNullException(nameof(smoothDampConfig));
            target = to;
            currentValue = from;
        }

        /// <summary>Vector2.SmoothDamp.</summary>
        protected override UnityEngine.Vector2 Evaluate(float deltaTime) {
            currentValue = UnityEngine.Vector2.SmoothDamp(currentValue, target, ref currentVelocity, smoothDampConfig.SmoothTime, smoothDampConfig.MaxSpeed, deltaTime);
            return currentValue;
        }
    }
}
