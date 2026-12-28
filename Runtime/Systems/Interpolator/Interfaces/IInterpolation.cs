namespace WealksPlayground.Systems.Interpolator.Runtime.Interfaces {
    /// <summary>Internal contract for all interpolation instances managed by the Interpolator.</summary>
    internal interface IInterpolation {
        /// <summary>Unique identifier used to register and look up this interpolation.</summary>
        public string Key { get; }

        /// <summary>True when the interpolation has reached its end condition.</summary>
        public bool IsCompleted { get; }

        /// <summary>True when the interpolation is paused and will skip Interpolate calls.</summary>
        public bool IsPaused { get; }

        /// <summary>Suspends evaluation without removing the interpolation.</summary>
        public void Pause();

        /// <summary>Resumes evaluation after a Pause call.</summary>
        public void Resume();

        /// <summary>Advances the interpolation by one step using the given delta time.</summary>
        /// <param name="time">Delta time in seconds for this step.</param>
        public void Interpolate(float time);

        /// <summary>Fires OnInterpolation with the final value and then OnComplete.</summary>
        public void Complete();
    }
}
