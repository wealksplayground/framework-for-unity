namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Service implemented by a plain class, without a component.</summary>
    public class CounterService : ICounterService {
        // Public properties
        public int Count { get; private set; }

        #region Public methods
        public void Add() {
            Count++;
        }
        #endregion
    }
}
