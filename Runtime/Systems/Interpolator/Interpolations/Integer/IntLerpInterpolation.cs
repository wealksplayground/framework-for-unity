using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Integer {
    /// <summary>
    /// Time-based Lerp interpolation for <see cref="int"/> values.
    /// The interpolated float result is rounded to the nearest integer each step.
    /// </summary>
    internal class IntLerpInterpolation : TimeInterpolation<int> {
        internal IntLerpInterpolation(int from, int to, TimeInterpolationConfiguration timeConfig, InterpolationConfiguration<int> configuration) : base(from, to, timeConfig, configuration) {
        }

        /// <summary>
        /// Linearly interpolates between <paramref name="from"/> and <paramref name="to"/> by <paramref name="t"/>,
        /// rounding the result to the nearest integer.
        /// </summary>
        protected override int Interpolate(int from, int to, float t) {
            return UnityEngine.Mathf.RoundToInt(UnityEngine.Mathf.LerpUnclamped(from, to, t));
        }
    }
}
