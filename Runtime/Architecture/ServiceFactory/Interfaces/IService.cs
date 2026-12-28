namespace WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces {
    /// <summary>
    /// Marker interface implemented by every service that can be registered in, resolved from,
    /// and removed by the <c>ServiceFactory</c>. It carries no members; it exists only to
    /// constrain the factory's generic type argument to valid service types.
    /// </summary>
    public interface IService {
    }
}
