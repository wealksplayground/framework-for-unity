using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Quaternion {
    /// <summary>Rotates a Quaternion towards a target at constant angular speed using Quaternion.RotateTowards.</summary>
    internal class QuaternionRotateTowardsInterpolation : SpeedInterpolation<UnityEngine.Quaternion> {
        internal QuaternionRotateTowardsInterpolation(UnityEngine.Quaternion from, UnityEngine.Quaternion to, SpeedInterpolationConfiguration speedConfig, InterpolationConfiguration<UnityEngine.Quaternion> configuration) : base(from, to, speedConfig, configuration) {
        }

        /// <summary>Quaternion.Angle.</summary>
        protected override float CalculateDistance(UnityEngine.Quaternion current, UnityEngine.Quaternion target) {
            return UnityEngine.Quaternion.Angle(current, target);
        }

        /// <summary>Quaternion.RotateTowards.</summary>
        protected override UnityEngine.Quaternion Interpolate(UnityEngine.Quaternion from, UnityEngine.Quaternion to, float v) {
            return UnityEngine.Quaternion.RotateTowards(from, to, v);
        }
    }
}
