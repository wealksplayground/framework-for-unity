using System;

namespace WealksPlayground.Systems.Interpolator.Runtime.Configurations {
    /// <summary>Shared configuration for any interpolation: unique key, per-frame callback and completion callback.</summary>
    /// <typeparam name="T">The interpolated value type.</typeparam>
    public class InterpolationConfiguration<T> {
        /// <summary>Unique string identifier used to register, pause, resume, and remove this interpolation.</summary>
        public string Key { get; set; }

        /// <summary>Invoked every frame with the current interpolated value.</summary>
        public Action<T> OnInterpolation { get; set; }

        /// <summary>Invoked once when the interpolation reaches its end condition.</summary>
        public Action OnComplete { get; set; }
    }
}
