using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Quaternion {
    /// <summary>Spherically interpolates a Quaternion from→to over a fixed duration using Quaternion.SlerpUnclamped.</summary>
    internal class QuaternionSlerpInterpolation : TimeInterpolation<UnityEngine.Quaternion> {
        internal QuaternionSlerpInterpolation(UnityEngine.Quaternion from, UnityEngine.Quaternion to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<UnityEngine.Quaternion> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>Quaternion.SlerpUnclamped.</summary>
        protected override UnityEngine.Quaternion Interpolate(UnityEngine.Quaternion from, UnityEngine.Quaternion to, float t) {
            return UnityEngine.Quaternion.SlerpUnclamped(from, to, t);
        }
    }
}
