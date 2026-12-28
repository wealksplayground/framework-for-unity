namespace WealksPlayground.Systems.Interpolator.Runtime.Configurations {
    /// <summary>Configuration for SmoothDamp interpolations: smooth time, max speed cap, and completion threshold.</summary>
    public class SmoothDampInterpolationConfiguration {
        /// <summary>Approximate time in seconds to reach the target. Passed directly to Mathf.SmoothDamp / Vector.SmoothDamp.</summary>
        public float SmoothTime { get; set; }

        /// <summary>Maximum speed cap. Default float.PositiveInfinity (uncapped).</summary>
        public float MaxSpeed { get; set; } = float.PositiveInfinity;

        /// <summary>Minimum remaining distance/magnitude at which the interpolation is considered complete. Default 0.001.</summary>
        public float Threshold { get; set; } = 0.001f;
    }
}
