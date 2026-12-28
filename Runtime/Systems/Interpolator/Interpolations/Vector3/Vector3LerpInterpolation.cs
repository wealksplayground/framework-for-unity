using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector3 {
    /// <summary>Lerps a Vector3 from→to over a fixed duration using Vector3.LerpUnclamped.</summary>
    internal class Vector3LerpInterpolation : TimeInterpolation<UnityEngine.Vector3> {
        internal Vector3LerpInterpolation(UnityEngine.Vector3 from, UnityEngine.Vector3 to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<UnityEngine.Vector3> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>Vector3.LerpUnclamped.</summary>
        protected override UnityEngine.Vector3 Interpolate(UnityEngine.Vector3 from, UnityEngine.Vector3 to, float t) {
            return UnityEngine.Vector3.LerpUnclamped(from, to, t);
        }
    }
}
