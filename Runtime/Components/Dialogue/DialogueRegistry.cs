using System;
using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Components.Dialogue.Runtime {
    /// <summary>
    /// Binds the event and function names referenced by a dialogue to the game-side callbacks that handle
    /// them. Events run a side-effecting callback; functions return a typed value the dialogue uses to
    /// evaluate its branches. A missing binding is an expected failure that logs an error instead of throwing.
    /// </summary>
    public sealed class DialogueRegistry {
        // Private variables
        private readonly Dictionary<string, Action<DialogueArguments>> events = new Dictionary<string, Action<DialogueArguments>>();
        private readonly Dictionary<string, Delegate> functions = new Dictionary<string, Delegate>();

        #region Public calls
        /// <summary>
        /// Registers the callback invoked when the dialogue raises the event named <paramref name="name"/>,
        /// replacing any previous binding. Returns <c>false</c> when the name or callback is missing.
        /// </summary>
        /// <param name="name">Event name as exported in the dialogue.</param>
        /// <param name="callback">Callback that receives the event arguments.</param>
        public bool RegisterEvent(string name, Action<DialogueArguments> callback) {
            if (string.IsNullOrEmpty(name) || callback == null) {
                Debug.LogError("Cannot register an event without a name and a callback.");
                return false;
            }

            events[name] = callback;
            return true;
        }

        /// <summary>
        /// Registers the function invoked when the dialogue evaluates the function named
        /// <paramref name="name"/>, replacing any previous binding. Returns <c>false</c> when the name or
        /// function is missing.
        /// </summary>
        /// <typeparam name="T">Return type the function produces; must match the exported return type.</typeparam>
        /// <param name="name">Function name as exported in the dialogue.</param>
        /// <param name="function">Function that receives the arguments and returns a value.</param>
        public bool RegisterFunction<T>(string name, Func<DialogueArguments, T> function) {
            if (string.IsNullOrEmpty(name) || function == null) {
                Debug.LogError("Cannot register a function without a name and a delegate.");
                return false;
            }

            functions[name] = function;
            return true;
        }

        /// <summary>
        /// Invokes the event bound to <paramref name="name"/> with <paramref name="arguments"/>. Returns
        /// <c>false</c> when no event is bound to that name.
        /// </summary>
        /// <param name="name">Event name to raise.</param>
        /// <param name="arguments">Arguments evaluated for the event.</param>
        public bool ProcessEvent(string name, DialogueArguments arguments) {
            if (events.TryGetValue(name, out var callback)) {
                callback(arguments);
                return true;
            }

            Debug.LogError($"No event is registered under the name '{name}'.");
            return false;
        }

        /// <summary>
        /// Invokes the function bound to <paramref name="name"/> with <paramref name="arguments"/> and returns
        /// its result. Returns <c>false</c> and a default result when no function of type
        /// <typeparamref name="T"/> is bound to that name.
        /// </summary>
        /// <typeparam name="T">Expected return type of the function.</typeparam>
        /// <param name="name">Function name to evaluate.</param>
        /// <param name="arguments">Arguments evaluated for the function.</param>
        /// <param name="result">The function result when the method returns <c>true</c>; otherwise the default.</param>
        public bool ProcessFunction<T>(string name, DialogueArguments arguments, out T result) {
            result = default;

            if (functions.TryGetValue(name, out var function) && function is Func<DialogueArguments, T> typed) {
                result = typed(arguments);
                return true;
            }

            Debug.LogError($"No function returning '{typeof(T).Name}' is registered under the name '{name}'.");
            return false;
        }
        #endregion
    }
}
