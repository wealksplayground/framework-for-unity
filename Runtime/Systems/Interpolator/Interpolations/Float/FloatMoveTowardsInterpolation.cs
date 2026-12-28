using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Float {
    /// <summary>Moves a float from→to at constant speed using Mathf.MoveTowards.</summary>
    internal class FloatMoveTowardsInterpolation : SpeedInterpolation<float> {
        internal FloatMoveTowardsInterpolation(float from, float to, SpeedInterpolationConfiguration speedConfig, InterpolationConfiguration<float> configuration) : base(from, to, speedConfig, configuration) {
        }

        /// <summary>Mathf.Abs(target - current).</summary>
        protected override float CalculateDistance(float current, float target) {
            return UnityEngine.Mathf.Abs(target - current);
        }

        /// <summary>Mathf.MoveTowards.</summary>
        protected override float Interpolate(float from, float to, float speed) {
            return UnityEngine.Mathf.MoveTowards(from, to, speed);
        }
    }
}
