using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector3 {
    /// <summary>Spherically interpolates a Vector3 from→to over a fixed duration using Vector3.SlerpUnclamped.</summary>
    internal class Vector3SlerpInterpolation : TimeInterpolation<UnityEngine.Vector3> {
        internal Vector3SlerpInterpolation(UnityEngine.Vector3 from, UnityEngine.Vector3 to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<UnityEngine.Vector3> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>Vector3.SlerpUnclamped.</summary>
        protected override UnityEngine.Vector3 Interpolate(UnityEngine.Vector3 from, UnityEngine.Vector3 to, float t) {
            return UnityEngine.Vector3.SlerpUnclamped(from, to, t);
        }
    }
}
