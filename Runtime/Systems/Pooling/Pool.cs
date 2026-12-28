using System;
using System.Collections.Generic;
using WealksPlayground.Systems.Pooling.Runtime.Components;
using WealksPlayground.Systems.Pooling.Runtime.Interface;

namespace WealksPlayground.Systems.Pooling.Runtime {
    /// <summary>
    /// A lazy, multi-type object pool. Stores and provides reusable instances keyed by the static type
    /// parameter <c>T</c> used at the call site, with an optional per-type capacity limit. The pool never creates objects itself:
    /// callers supply instances through <see cref="TryReturn{T}(T)"/> and retrieve them via
    /// <see cref="TryGet{T}(out T)"/>.
    /// </summary>
    public class Pool {
        // Private variables
        private readonly Dictionary<Type, IPool> pools;
        private readonly int? maxSizePerType;

        /// <summary>Initializes a new instance of the <see cref="Pool"/> class.</summary>
        /// <param name="maxSizePerType">
        /// Optional maximum number of instances retained per type. When <c>null</c>, each type-specific
        /// pool grows unbounded; when set, returns that would exceed the limit are discarded.
        /// </param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxSizePerType"/> is negative.</exception>
        public Pool(int? maxSizePerType = null) {
            if (maxSizePerType < 0)
                throw new ArgumentOutOfRangeException(nameof(maxSizePerType), maxSizePerType, "The maximum size per type cannot be negative.");

            pools = new Dictionary<Type, IPool>();
            this.maxSizePerType = maxSizePerType;
        }

        #region Public methods
        /// <summary>Attempts to retrieve a pooled instance of type <typeparamref name="T"/>. Unity objects destroyed while pooled are dropped, never returned.</summary>
        /// <typeparam name="T">Reference type to retrieve. Instances are keyed by this static type parameter, not the object's runtime type.</typeparam>
        /// <param name="entity">When this method returns <c>true</c>, contains the retrieved instance; otherwise <c>null</c>.</param>
        /// <returns>
        /// <c>true</c> if an instance was available and returned; <c>false</c> when no pool exists for
        /// <typeparamref name="T"/> or it is empty, in which case the caller is responsible for creating a new instance.
        /// </returns>
        public bool TryGet<T>(out T entity) where T : class {
            if (pools.TryGetValue(typeof(T), out var pool) && pool.TryGet(out var obj) && obj is T typedObj) {
                entity = typedObj;
                return true;
            }

            entity = default;
            return false;
        }

        /// <summary>Attempts to return a sequence of instances to the pool, stopping at the first one that cannot be stored.</summary>
        /// <typeparam name="T">Reference type of the instances being returned.</typeparam>
        /// <param name="entities">Instances to return. Must not be <c>null</c>.</param>
        /// <param name="entitiesAdded">Number of instances successfully stored before this method returned.</param>
        /// <returns>
        /// <c>true</c> if every instance was stored; <c>false</c> as soon as one is rejected because its
        /// type-specific pool has reached <c>maxSizePerType</c> or already holds it.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="entities"/> is <c>null</c>.</exception>
        public bool TryReturn<T>(IEnumerable<T> entities, out int entitiesAdded) where T : class {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            entitiesAdded = 0;
            foreach (var entity in entities) {
                if (TryReturn(entity)) entitiesAdded++;
                else return false;
            }

            return true;
        }

        /// <summary>Attempts to return a single instance to the pool, lazily creating the type-specific pool on first use.</summary>
        /// <typeparam name="T">Reference type of the instance being returned. Determines the pool key.</typeparam>
        /// <param name="entity">Instance to return. Must not be <c>null</c>.</param>
        /// <returns>
        /// <c>true</c> if the instance was stored; <c>false</c> when the type-specific pool is full
        /// (it has reached <c>maxSizePerType</c>) or already holds this same instance.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="entity"/> is <c>null</c>.</exception>
        public bool TryReturn<T>(T entity) where T : class {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            if (!pools.TryGetValue(typeof(T), out var pool)) {
                pool = new TypedPool<T>(maxSizePerType);
                pools[typeof(T)] = pool;
            }

            return pool.TryReturn(entity);
        }
        #endregion
    }
}