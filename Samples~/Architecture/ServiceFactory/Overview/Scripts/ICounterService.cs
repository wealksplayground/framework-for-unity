using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Contract of a counter.</summary>
    public interface ICounterService : IService {
        int Count { get; }
        void Add();
    }
}
