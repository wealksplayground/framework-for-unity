using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector2 {
    /// <summary>Lerps a Vector2 from→to over a fixed duration using Vector2.LerpUnclamped.</summary>
    internal class Vector2LerpInterpolation : TimeInterpolation<UnityEngine.Vector2> {
        internal Vector2LerpInterpolation(UnityEngine.Vector2 from, UnityEngine.Vector2 to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<UnityEngine.Vector2> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>Vector2.LerpUnclamped.</summary>
        protected override UnityEngine.Vector2 Interpolate(UnityEngine.Vector2 from, UnityEngine.Vector2 to, float t) {
            return UnityEngine.Vector2.LerpUnclamped(from, to, t);
        }
    }
}
