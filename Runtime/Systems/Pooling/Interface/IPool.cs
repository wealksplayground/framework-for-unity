namespace WealksPlayground.Systems.Pooling.Runtime.Interface {
    /// <summary>Internal contract for a single-type object pool managed by <see cref="Pool"/>.</summary>
    internal interface IPool {
        /// <summary>Attempts to retrieve a stored instance from the pool.</summary>
        /// <param name="entity">When this method returns <c>true</c>, contains the retrieved instance; otherwise <c>null</c>.</param>
        /// <returns><c>true</c> if an instance was available; otherwise <c>false</c>.</returns>
        bool TryGet(out object entity);

        /// <summary>Attempts to store an instance in the pool.</summary>
        /// <param name="entity">Instance to store.</param>
        /// <returns><c>true</c> if the instance was stored; <c>false</c> when the pool is full or already holds the instance.</returns>
        bool TryReturn(object entity);
    }
}