using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Float {
    /// <summary>Lerps a float angle from→to over a fixed duration along the shortest arc (handles 360° wrap-around).</summary>
    internal class FloatLerpAngleInterpolation : TimeInterpolation<float> {
        internal FloatLerpAngleInterpolation(float from, float to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<float> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>Same result as Mathf.LerpAngle, which has no unclamped version.</summary>
        protected override float Interpolate(float from, float to, float t) {
            return from + UnityEngine.Mathf.DeltaAngle(from, to) * t;
        }
    }
}
