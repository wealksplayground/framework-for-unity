namespace WealksPlayground.Systems.Interpolator.Runtime.Configurations {
    /// <summary>Configuration for speed-based interpolations: constant speed with a distance threshold for completion.</summary>
    public class SpeedInterpolationConfiguration {
        /// <summary>Units per second. Must be greater than zero.</summary>
        public float Speed { get; set; }

        /// <summary>Minimum remaining distance at which the interpolation is considered complete. Default 0.001.</summary>
        public float Threshold { get; set; } = 0.001f;
    }
}
