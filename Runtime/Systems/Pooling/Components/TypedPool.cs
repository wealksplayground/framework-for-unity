using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using WealksPlayground.Systems.Pooling.Runtime.Interface;

namespace WealksPlayground.Systems.Pooling.Runtime.Components {
    /// <summary>
    /// A single-type object pool backing <see cref="Pool"/>. Stores instances of <typeparamref name="T"/>
    /// on a LIFO stack with an optional capacity limit.
    /// </summary>
    /// <typeparam name="T">Reference type stored by this pool.</typeparam>
    internal class TypedPool<T> : IPool {
        // Private variables
        private readonly Stack<T> entities;
        private readonly HashSet<object> pooledEntities;
        private readonly int? maxSize;

        /// <summary>Initializes a new instance of the <see cref="TypedPool{T}"/> class.</summary>
        /// <param name="maxSize">Optional maximum number of instances retained. When <c>null</c>, the pool grows unbounded.</param>
        internal TypedPool(int? maxSize) {
            entities = maxSize.HasValue ? new Stack<T>(maxSize.Value) : new Stack<T>();
            pooledEntities = new HashSet<object>(new ReferenceComparer());
            this.maxSize = maxSize;
        }

        #region Internal methods
        /// <summary>Attempts to pop an instance from the top of the stack, dropping the Unity objects destroyed while pooled.</summary>
        /// <param name="entity">When this method returns <c>true</c>, contains the popped instance; otherwise <c>null</c>.</param>
        /// <returns><c>true</c> if an instance was available; otherwise <c>false</c>.</returns>
        bool IPool.TryGet(out object entity) {
            while (entities.TryPop(out var item)) {
                pooledEntities.Remove(item);
                if (!IsDestroyed(item)) {
                    entity = item;
                    return true;
                }
            }

            entity = null;
            return false;
        }

        /// <summary>Attempts to push an instance onto the stack, discarding it when the pool is full.</summary>
        /// <param name="entity">Instance to store. Must be assignable to <typeparamref name="T"/>.</param>
        /// <returns><c>true</c> if the instance was stored; <c>false</c> when the pool has reached its maximum size or already holds the instance.</returns>
        /// <exception cref="ArgumentException">Thrown when <paramref name="entity"/> is not of type <typeparamref name="T"/>.</exception>
        bool IPool.TryReturn(object entity) {
            if (entity is not T typedEntity)
                throw new ArgumentException($"The object is not of the expected type '{typeof(T).Name}'.", nameof(entity));
            if (maxSize.HasValue && entities.Count >= maxSize.Value)
                return false;
            if (!pooledEntities.Add(typedEntity))
                return false;

            entities.Push(typedEntity);
            return true;
        }
        #endregion

        #region Auxiliar functions
        // A destroyed Unity object is still a valid reference: only its own operator reports it as null.
        private static bool IsDestroyed(T entity) => entity is UnityEngine.Object unityObject && unityObject == null;
        #endregion

        // Compares by reference: two distinct instances that override Equals must both be poolable.
        private sealed class ReferenceComparer : IEqualityComparer<object> {
            bool IEqualityComparer<object>.Equals(object left, object right) => ReferenceEquals(left, right);
            int IEqualityComparer<object>.GetHashCode(object entity) => RuntimeHelpers.GetHashCode(entity);
        }
    }
}