using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Float {
    /// <summary>Lerps a float from→to over a fixed duration using Mathf.LerpUnclamped.</summary>
    internal class FloatLerpInterpolation : TimeInterpolation<float> {
        internal FloatLerpInterpolation(float from, float to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<float> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>Mathf.LerpUnclamped.</summary>
        protected override float Interpolate(float from, float to, float t) {
            return UnityEngine.Mathf.LerpUnclamped(from, to, t);
        }
    }
}
