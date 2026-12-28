namespace WealksPlayground.Architecture.Blackboard.Runtime.POCOs {
    /// <summary>
    /// Base type for blackboard keys. Used only as the shared dictionary key type;
    /// create keys through <see cref="BlackboardKey{T}"/> rather than this type directly.
    /// </summary>
    public abstract class BlackboardKey { }

    /// <summary>
    /// Strongly-typed blackboard key that binds an entry to its value type <typeparamref name="T"/>,
    /// letting the store enforce the value type at compile time. Each instance is a unique identity,
    /// so distinct instances address distinct entries.
    /// </summary>
    public sealed class BlackboardKey<T> : BlackboardKey { }
}
