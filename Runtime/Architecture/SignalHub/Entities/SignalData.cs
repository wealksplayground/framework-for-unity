using System;
using System.Collections.Generic;

namespace WealksPlayground.Architecture.SignalHub.Runtime.Entities {
    /// <summary>
    /// Internal per-signal state managed by the SignalHub: a registration flag and the set of
    /// subscribed callbacks. Notifies its subscribers only while the signal is registered.
    /// </summary>
    internal sealed class SignalData {
        // Public properties
        /// <summary>True when the signal is registered and eligible to notify its subscribers.</summary>
        public bool IsRegistered => isRegistered;

        /// <summary>True when the signal is unregistered and has no subscribers, so the entry can be safely pruned.</summary>
        public bool IsEmpty => !isRegistered && callbacks.Count == 0;

        // Private variables
        private bool isRegistered;
        private readonly HashSet<Action> callbacks;
        private Action[] notifyCache;
        private bool cacheDirty;

        /// <summary>Initializes empty state: unregistered and with no subscribers.</summary>
        public SignalData() {
            isRegistered = false;
            callbacks = new HashSet<Action>();
            notifyCache = Array.Empty<Action>();
            cacheDirty = false;
        }

        #region Public calls
        /// <summary>Sets the registration flag.</summary>
        /// <param name="value">New registration state.</param>
        public void SetRegistered(bool value) {
            isRegistered = value;
        }

        /// <summary>Adds a callback to the subscriber set. Returns false if it was already present.</summary>
        /// <param name="callback">Callback to add.</param>
        public bool TryAddCallback(Action callback) {
            if (callbacks.Add(callback)) {
                cacheDirty = true;
                return true;
            }

            return false;
        }

        /// <summary>Removes a callback from the subscriber set. Returns false if it was not present.</summary>
        /// <param name="callback">Callback to remove.</param>
        public bool TryRemoveCallback(Action callback) {
            if (callbacks.Remove(callback)) {
                cacheDirty = true;
                return true;
            }

            return false;
        }

        /// <summary>Invokes every subscribed callback when the signal is registered and has subscribers.</summary>
        public void Notify() {
            if (cacheDirty) {
                notifyCache = callbacks.Count > 0 ? new Action[callbacks.Count] : Array.Empty<Action>();
                callbacks.CopyTo(notifyCache);
                cacheDirty = false;
            }

            // Local reference: a callback may clear the signal or notify it again, which replaces the cache.
            var snapshot = notifyCache;
            if (isRegistered && snapshot.Length > 0)
                for (var i = snapshot.Length - 1; i >= 0; i--)
                    snapshot[i]?.Invoke();
        }

        /// <summary>Removes all subscribed callbacks and resets the notify cache.</summary>
        public void Clear() {
            callbacks.Clear();
            notifyCache = Array.Empty<Action>();
            cacheDirty = false;
        }
        #endregion
    }
}
