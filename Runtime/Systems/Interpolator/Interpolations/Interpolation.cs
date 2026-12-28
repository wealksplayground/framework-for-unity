using System;
using WealksPlayground.Systems.Interpolator.Runtime.Interfaces;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations {
    /// <summary>
    /// Base class for all interpolations. Manages pause state and delegates evaluation to subclasses.
    /// Fires OnInterpolation and OnComplete callbacks.
    /// </summary>
    /// <typeparam name="T">The interpolated value type.</typeparam>
	internal abstract class Interpolation<T> : IInterpolation {
        // Public properties
        /// <summary>Unique key from InterpolationConfiguration.</summary>
        public string Key => configuration.Key;

        /// <summary>Whether evaluation is currently suspended.</summary>
        public bool IsPaused => isPaused;

        /// <summary>End condition implemented by each subclass.</summary>
        public abstract bool IsCompleted { get; }

        // Protected properties
        protected abstract T FinalValue { get; }

        // Private variables
        private readonly InterpolationConfiguration<T> configuration;
        private bool isPaused;
        private bool isCompletedRaised;

        /// <summary>Initializes the interpolation with the given configuration.</summary>
        /// <param name="configuration">Shared configuration.</param>
        /// <exception cref="ArgumentNullException">Thrown when configuration is null.</exception>
        protected Interpolation(InterpolationConfiguration<T> configuration) {
            this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            isPaused = false;
            isCompletedRaised = false;
        }

        #region Public calls
        /// <summary>Advances one step and fires OnInterpolation with the result. Does nothing while paused or once completed.</summary>
        /// <param name="deltaTime">Delta time in seconds.</param>
        public void Interpolate(float deltaTime) {
            if (!IsPaused && !IsCompleted) {
                var value = Evaluate(deltaTime);
                configuration.OnInterpolation?.Invoke(value);
            }
        }

        /// <summary>Suspends evaluation.</summary>
        public void Pause() {
            isPaused = true;
        }

        /// <summary>Resumes evaluation.</summary>
        public void Resume() {
            isPaused = false;
        }

        /// <summary>Fires OnInterpolation with the final value and then OnComplete, if they haven't been raised yet.</summary>
        public void Complete() {
            if (!isCompletedRaised) {
                isCompletedRaised = true;
                configuration.OnInterpolation?.Invoke(FinalValue);
                configuration.OnComplete?.Invoke();
            }
        }
        #endregion

        #region Protected methods
        /// <summary>Computes and returns the next interpolated value.</summary>
        /// <param name="deltaTime">Delta time in seconds.</param>
        protected abstract T Evaluate(float deltaTime);
        #endregion
    }
}
