using WealksPlayground.Systems.Interpolator.Runtime.Configurations;

namespace WealksPlayground.Systems.Interpolator.Runtime.Interpolations {
    /// <summary>
    /// Interpolation that holds a mutable from value and a fixed to value. Allows speed-based interpolations
    /// to advance from by calling SetFrom each step.
    /// </summary>
    /// <typeparam name="T">The interpolated value type.</typeparam>
	internal abstract class StatefulInterpolation<T> : Interpolation<T> {
        // Protected properties
        protected override T FinalValue => to;

        // Private variables
        private T from;
        private readonly T to;

        /// <summary>Initializes with starting value, target, and configuration.</summary>
        /// <param name="from">Starting value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="configuration">Shared configuration.</param>
        protected StatefulInterpolation(T from, T to, InterpolationConfiguration<T> configuration) : base(configuration) {
            this.from = from;
            this.to = to;
        }

        /// <summary>Updates the current from value; used by SpeedInterpolation to advance the starting point each frame.</summary>
        /// <param name="value">New from value.</param>
        protected void SetFrom(T value) {
            from = value;
        }

        /// <summary>Evaluates one step using the stored from/to values.</summary>
        /// <param name="deltaTime">Delta time in seconds.</param>
        protected override T Evaluate(float deltaTime) {
            return Evaluate(from, to, deltaTime);
        }

        /// <summary>Computes the next interpolated value.</summary>
        /// <param name="from">Current start value.</param>
        /// <param name="to">Target value.</param>
        /// <param name="deltaTime">Delta time in seconds.</param>
        protected abstract T Evaluate(T from, T to, float deltaTime);
    }
}
