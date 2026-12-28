using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector2 {
    /// <summary>Moves a Vector2 from→to at constant speed using Vector2.MoveTowards.</summary>
    internal class Vector2MoveTowardsInterpolation : SpeedInterpolation<UnityEngine.Vector2> {
        internal Vector2MoveTowardsInterpolation(UnityEngine.Vector2 from, UnityEngine.Vector2 to, SpeedInterpolationConfiguration speedConfig, InterpolationConfiguration<UnityEngine.Vector2> configuration) : base(from, to, speedConfig, configuration) {
        }

        /// <summary>Vector2.Distance.</summary>
        protected override float CalculateDistance(UnityEngine.Vector2 current, UnityEngine.Vector2 target) {
            return UnityEngine.Vector2.Distance(current, target);
        }

        /// <summary>Vector2.MoveTowards.</summary>
        protected override UnityEngine.Vector2 Interpolate(UnityEngine.Vector2 from, UnityEngine.Vector2 to, float speed) {
            return UnityEngine.Vector2.MoveTowards(from, to, speed);
        }
    }
}
