using System;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector3 {
    /// <summary>Smoothly damps a Vector3 towards a target using Vector3.SmoothDamp.</summary>
    internal class Vector3SmoothDampInterpolation : Interpolation<UnityEngine.Vector3> {
        // Public properties
        /// <summary>True when the distance between currentValue and target is within the configured threshold.</summary>
        public override bool IsCompleted => UnityEngine.Vector3.Distance(currentValue, target) <= smoothDampConfig.Threshold;

        // Protected properties
        protected override UnityEngine.Vector3 FinalValue => target;

        // Private variables
        private readonly SmoothDampInterpolationConfiguration smoothDampConfig;
        private readonly UnityEngine.Vector3 target;
        private UnityEngine.Vector3 currentVelocity;
        private UnityEngine.Vector3 currentValue;

        internal Vector3SmoothDampInterpolation(UnityEngine.Vector3 from, UnityEngine.Vector3 to, SmoothDampInterpolationConfiguration smoothDampConfig, InterpolationConfiguration<UnityEngine.Vector3> configuration) : base(configuration) {
            this.smoothDampConfig = smoothDampConfig ?? throw new ArgumentNullException(nameof(smoothDampConfig));
            target = to;
            currentValue = from;
        }

        /// <summary>Vector3.SmoothDamp.</summary>
        protected override UnityEngine.Vector3 Evaluate(float deltaTime) {
            currentValue = UnityEngine.Vector3.SmoothDamp(currentValue, target, ref currentVelocity, smoothDampConfig.SmoothTime, smoothDampConfig.MaxSpeed, deltaTime);
            return currentValue;
        }
    }
}
