using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector3 {
    /// <summary>Moves a Vector3 from→to at constant speed using Vector3.MoveTowards.</summary>
    internal class Vector3MoveTowardsInterpolation : SpeedInterpolation<UnityEngine.Vector3> {
        internal Vector3MoveTowardsInterpolation(UnityEngine.Vector3 from, UnityEngine.Vector3 to, SpeedInterpolationConfiguration speedConfig, InterpolationConfiguration<UnityEngine.Vector3> configuration) : base(from, to, speedConfig, configuration) {
        }

        /// <summary>Vector3.Distance.</summary>
        protected override float CalculateDistance(UnityEngine.Vector3 current, UnityEngine.Vector3 target) {
            return UnityEngine.Vector3.Distance(current, target);
        }

        /// <summary>Vector3.MoveTowards.</summary>
        protected override UnityEngine.Vector3 Interpolate(UnityEngine.Vector3 from, UnityEngine.Vector3 to, float speed) {
            return UnityEngine.Vector3.MoveTowards(from, to, speed);
        }
    }
}
