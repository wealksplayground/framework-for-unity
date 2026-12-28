using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Color {
    /// <summary>Lerps a Color from→to over a fixed duration using Color.LerpUnclamped.</summary>
    internal class ColorLerpInterpolation : TimeInterpolation<UnityEngine.Color> {
        internal ColorLerpInterpolation(UnityEngine.Color from, UnityEngine.Color to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<UnityEngine.Color> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>Color.LerpUnclamped.</summary>
        protected override UnityEngine.Color Interpolate(UnityEngine.Color from, UnityEngine.Color to, float t) {
            return UnityEngine.Color.LerpUnclamped(from, to, t);
        }
    }
}
