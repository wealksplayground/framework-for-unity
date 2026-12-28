using System;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;

namespace WealksPlayground.Architecture.ServiceFactory.Runtime {
    /// <summary>
    /// Static service locator that registers, resolves, and removes services by their explicit type.
    /// Acts as a decoupling layer between service consumers and implementations without relying on a
    /// singleton or a DI container. Each entry is keyed by the type argument supplied to the call —
    /// typically the <see cref="IService"/> interface the service is exposed through.
    /// </summary>
    public static class ServiceFactory {
        // Private variables
        private static readonly Dictionary<Type, IService> services;

        /// <summary>Initializes the backing service registry.</summary>
        static ServiceFactory() {
            services = new Dictionary<Type, IService>();
        }

        #region Public calls
        /// <summary>
        /// Registers a service instance under the explicit type <typeparamref name="T"/>. Never overwrites
        /// an existing entry: if a service is already registered for <typeparamref name="T"/>, the registry
        /// is left untouched.
        /// </summary>
        /// <typeparam name="T">Type the service is registered and later resolved under; typically an interface extending <see cref="IService"/>.</typeparam>
        /// <param name="service">Service instance to register.</param>
        /// <returns><c>true</c> if the service was registered; <c>false</c> if it is null or one already exists for <typeparamref name="T"/>.</returns>
        public static bool TryRegister<T>(T service) where T : class, IService {
            if (service == null)
                return false;

            return services.TryAdd(typeof(T), service);
        }

        /// <summary>Removes the service registered under the explicit type <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">Type the service was registered under.</typeparam>
        /// <returns><c>true</c> if a service was removed; <c>false</c> if none was registered for <typeparamref name="T"/>.</returns>
        public static bool TryUnregister<T>() where T : class, IService {
            var type = typeof(T);
            return services.Remove(type);
        }

        /// <summary>
        /// Removes the service registered under the explicit type <typeparamref name="T"/> only when it is
        /// <paramref name="service"/>. Prefer it when tearing down a provider: a duplicate whose registration was
        /// rejected cannot remove the original.
        /// </summary>
        /// <typeparam name="T">Type the service was registered under.</typeparam>
        /// <param name="service">Instance expected to be registered.</param>
        /// <returns><c>true</c> if the service was removed; <c>false</c> if it is null or not the one registered for <typeparamref name="T"/>.</returns>
        public static bool TryUnregister<T>(T service) where T : class, IService {
            if (service != null && services.TryGetValue(typeof(T), out var registered) && ReferenceEquals(registered, service))
                return services.Remove(typeof(T));

            return false;
        }

        /// <summary>Resolves the service registered under the explicit type <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">Type the service was registered under.</typeparam>
        /// <param name="service">When this method returns <c>true</c>, holds the resolved service; otherwise its default value.</param>
        /// <returns><c>true</c> if a matching service was found; otherwise <c>false</c>.</returns>
        public static bool TryGet<T>(out T service) where T : class, IService {
            var type = typeof(T);
            if (services.TryGetValue(type, out var registered) && registered is T typedService) {
                service = typedService;
                return true;
            }

            service = default!;
            return false;
        }

        /// <summary>Removes every registered service, leaving the factory empty.</summary>
        public static void Clear() {
            services.Clear();
        }
        #endregion

        #region Private methods
        // Clears persistent static state when entering Play Mode without Domain Reload, preventing
        // leaked services and stale references from surviving across play sessions.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnEnterPlayMode() => Clear();
        #endregion
    }
}
