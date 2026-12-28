using System;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Architecture.SignalHub.Runtime.Entities;

namespace WealksPlayground.Architecture.SignalHub.Runtime {
    /// <summary>
    /// Static hub that decouples scripts through named signals. Scripts register signals, subscribe
    /// callbacks, notify subscribers, and unsubscribe — all keyed by a <see cref="Signal"/> identity
    /// (Source type + Event name). Engine-agnostic and free of MonoBehaviour dependencies.
    /// </summary>
    public static class SignalHub {
        // Private variables    
        private static readonly Dictionary<Signal, SignalData> signals = new();

        #region Public calls
        /// <summary>
        /// Registers the signal so it can be notified. If the signal was previously created by a
        /// subscription it is marked as registered; when NotifyImmediate is set, current subscribers
        /// are notified immediately (replay/sticky semantics).
        /// </summary>
        /// <param name="signal">Signal identity (Source + Event) to register.</param>
        public static bool TryRegister(Signal signal) {
            if (signal.Source == null)
                return false;
            if (string.IsNullOrWhiteSpace(signal.Event))
                return false;
            if (signals.TryGetValue(signal, out var data) && data.IsRegistered)
                return false;

            if (data == null) {
                data = new SignalData();
                data.SetRegistered(true);
                signals[signal] = data;
            } else {
                data.SetRegistered(true);
                if (signal.NotifyImmediate) data.Notify();
            }

            return true;
        }

        /// <summary>
        /// Marks the signal as unregistered. Subscribers remain, but TryNotify calls are ignored until
        /// the signal is registered again.
        /// </summary>
        /// <param name="signal">Signal identity to unregister.</param>
        public static bool TryUnregister(Signal signal) {
            if (!signals.TryGetValue(signal, out var data) || !data.IsRegistered)
                return false;

            data.SetRegistered(false);
            if (data.IsEmpty) signals.Remove(signal);
            return true;
        }

        /// <summary>
        /// Subscribes a callback to the signal. If the signal is already registered and NotifyImmediate
        /// is set, the callback is invoked once immediately (replay/sticky semantics).
        /// </summary>
        /// <param name="signal">Signal identity to subscribe to.</param>
        /// <param name="callback">Parameterless callback invoked when the signal is notified.</param>
        public static bool TrySubscribe(Signal signal, Action callback) {
            if (callback == null)
                return false;
            if (signals.TryGetValue(signal, out var data) && !data.TryAddCallback(callback))
                return false;

            if (data == null) {
                data = new SignalData();
                data.TryAddCallback(callback);
                signals[signal] = data;
            } else if (signal.NotifyImmediate && data.IsRegistered) callback.Invoke();

            return true;
        }

        /// <summary>Removes a previously subscribed callback from the signal.</summary>
        /// <param name="signal">Signal identity to unsubscribe from.</param>
        /// <param name="callback">Callback to remove.</param>
        public static bool TryUnsubscribe(Signal signal, Action callback) {
            if (callback == null)
                return false;
            if (!signals.TryGetValue(signal, out var data))
                return false;
            if (!data.TryRemoveCallback(callback))
                return false;

            if (data.IsEmpty) signals.Remove(signal);
            return true;
        }

        /// <summary>
        /// Invokes every callback subscribed to the signal. Returns <c>false</c>, without invoking any, when the
        /// signal is not registered.
        /// </summary>
        /// <param name="signal">Signal identity to notify.</param>
        public static bool TryNotify(Signal signal) {
            if (!signals.TryGetValue(signal, out var data) || !data.IsRegistered)
                return false;

            data.Notify();
            return true;
        }

        /// <summary>Clears all registered signals and subscriptions. Use with caution, as this will remove all signal data.</summary>
        public static void Clear() {
            foreach (var data in signals.Values)
                data.Clear();

            signals.Clear();
        }
        #endregion

        #region Private methods
        // Clears persistent static state when entering Play Mode without Domain Reload, preventing
        // leaked subscribers and stale signal data from surviving across play sessions.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnEnterPlayMode() => Clear();
        #endregion
    }
}
