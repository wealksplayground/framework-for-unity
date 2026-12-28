using UnityEngine;

namespace WealksPlayground.Systems.Interpolator.Runtime.Configurations {
    /// <summary>Configuration for time-based interpolations: fixed duration with optional AnimationCurve remapping.</summary>
    public class TimeInterpolationConfiguration {
        /// <summary>Optional AnimationCurve applied to the normalized time [0,1] before passing it to Interpolate. Null means linear.</summary>
        public AnimationCurve Curve { get; set; }

        /// <summary>Total duration in seconds. Must be greater than zero.</summary>
        public float Duration { get; set; }

        /// <summary>If true, clamps the curve output to [0,1]. If false, a curve that overshoots carries the value past its limits.</summary>
        public bool ClampCurveResult { get; set; }
    }
}
