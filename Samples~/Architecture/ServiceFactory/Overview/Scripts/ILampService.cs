using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Contract of the lamp. Its users never know which lamp they get.</summary>
    public interface ILampService : IService {
        bool IsOn { get; }
        void Toggle();
    }
}
