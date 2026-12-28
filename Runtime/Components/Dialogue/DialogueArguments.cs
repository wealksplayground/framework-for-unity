using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Components.Dialogue.Runtime {
    /// <summary>
    /// Typed, name-keyed container of the argument values passed to a dialogue event or function. Values are
    /// read with <see cref="Get{T}"/> / <see cref="TryGet{T}"/>; an unknown name or an incompatible type is an
    /// expected failure that logs an error and returns the default rather than throwing.
    /// </summary>
    public sealed class DialogueArguments {
        // Private variables
        private readonly Dictionary<string, object> values = new Dictionary<string, object>();

        #region Public calls
        /// <summary>Stores <paramref name="value"/> under <paramref name="name"/>, replacing any existing entry.</summary>
        /// <param name="name">Argument name, matching the parameter name declared by the event or function.</param>
        /// <param name="value">Argument value to store.</param>
        public void Set(string name, object value) {
            values[name] = value;
        }

        /// <summary>
        /// Reads the argument stored under <paramref name="name"/> as <typeparamref name="T"/>. Returns
        /// <c>false</c> and a default value when the name is unknown or the stored value is not convertible.
        /// </summary>
        /// <typeparam name="T">Type to read the argument as.</typeparam>
        /// <param name="name">Argument name to read.</param>
        /// <param name="value">The converted value when the method returns <c>true</c>; otherwise the default.</param>
        public bool TryGet<T>(string name, out T value) {
            value = default;

            if (!values.TryGetValue(name, out var stored)) {
                Debug.LogError($"Dialogue argument '{name}' was not provided.");
                return false;
            }

            if (stored is T typed) {
                value = typed;
                return true;
            }

            try {
                value = (T)System.Convert.ChangeType(stored, typeof(T));
                return true;
            }
            catch (System.Exception) { Debug.LogError($"Dialogue argument '{name}' is not convertible to '{typeof(T).Name}'."); }
            return false;
        }

        /// <summary>
        /// Reads the argument stored under <paramref name="name"/> as <typeparamref name="T"/>, returning the
        /// default value when the name is unknown or the stored value is not convertible.
        /// </summary>
        /// <typeparam name="T">Type to read the argument as.</typeparam>
        /// <param name="name">Argument name to read.</param>
        public T Get<T>(string name) {
            return TryGet<T>(name, out var value) ? value : default;
        }
        #endregion
    }
}
