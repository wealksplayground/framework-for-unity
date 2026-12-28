using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Architecture.Blackboard.Runtime.POCOs;

namespace WealksPlayground.Architecture.Blackboard.Runtime {
    /// <summary>
    /// Static key-value store that lets decoupled scripts share data through strongly-typed keys,
    /// without holding direct references to each other. Each entry is addressed by a
    /// <see cref="BlackboardKey{T}"/>, which binds the entry to its value type.
    /// </summary>
    public static class Blackboard {
        // Private variables
        private static readonly Dictionary<BlackboardKey, object> registry = new();

        #region Public calls
        /// <summary>Stores a value under the given key. Returns false if the key already holds a value.</summary>
        /// <param name="key">Typed key that addresses the entry.</param>
        /// <param name="value">Value to store.</param>
        public static bool TryAdd<T>(BlackboardKey<T> key, T value) {
            return registry.TryAdd(key, value);
        }

        /// <summary>Updates the value stored under an existing key. Returns false if the key holds no value.</summary>
        /// <param name="key">Typed key that addresses the entry.</param>
        /// <param name="value">New value to store.</param>
        public static bool TrySet<T>(BlackboardKey<T> key, T value) {
            if (registry.TryGetValue(key, out var objValue) && (objValue == null || objValue is T)) {
                registry[key] = value;
                return true;
            }

            return false;
        }

        /// <summary>Retrieves the value stored under the given key. Returns false if the key holds no value.</summary>
        /// <param name="key">Typed key that addresses the entry.</param>
        /// <param name="value">When this method returns true, holds the stored value; otherwise its default value.</param>
        public static bool TryGet<T>(BlackboardKey<T> key, out T value) {
            if (registry.TryGetValue(key, out var objValue) && (objValue == null || objValue is T)) {
                    value = (T)(objValue ?? default(T));
                    return true;
            }

            value = default;
            return false;
        }

        /// <summary>Removes the value stored under the given key. Returns false if the key holds no value.</summary>
        /// <param name="key">Typed key that addresses the entry.</param>
        public static bool TryRemove<T>(BlackboardKey<T> key) {
            return registry.Remove(key);
        }

        /// <summary>Removes all entries from the blackboard.</summary>
        public static void Clear() {
            registry.Clear();
        }
        #endregion

        #region Private methods
        // Clears persistent static state when entering Play Mode without Domain Reload, preventing
        // stale entries from surviving across play sessions.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnEnterPlayMode() => Clear();
        #endregion
    }
}
