using System;
using UnityEngine;

namespace WealksPlayground.Systems.SerializeHandling.Runtime {
    /// <summary>
    /// Abstract base for serialization back-ends. Centralizes the Try-pattern wrapping and error logging
    /// around the format-specific conversion, so callers turn an object graph into a storable string and back
    /// without depending on a concrete serializer. The physical storage decides nothing here — this layer
    /// deals only with <c>object &lt;-&gt; string</c>.
    /// </summary>
    public abstract class SerializeHandler {
        #region Public methods
        /// <summary>
        /// Serializes <paramref name="data"/> into its string representation. Returns <c>false</c> and a
        /// <c>null</c> content when serialization throws or the handler returns <c>null</c>.
        /// </summary>
        /// <typeparam name="T">The type of the value to serialize.</typeparam>
        /// <param name="data">The value to serialize.</param>
        /// <param name="content">The serialized content when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        public bool TrySerialize<T>(T data, out string content) {
            content = null;

            try {
                content = SerializeContent(data);
                return content != null;
            }
            catch (Exception ex) { Debug.LogError($"Failed to serialize content: {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Deserializes <paramref name="content"/> into a value of type <typeparamref name="T"/>. Returns
        /// <c>false</c> when the content is <c>null</c> or empty, the deserialized result is <c>null</c>, or the
        /// conversion throws.
        /// </summary>
        /// <typeparam name="T">The target type to deserialize into.</typeparam>
        /// <param name="content">The serialized content to parse.</param>
        /// <param name="data">The deserialized value when the method returns <c>true</c>; otherwise the default.</param>
        public bool TryDeserialize<T>(string content, out T data) {
            data = default;

            if (string.IsNullOrEmpty(content)) {
                Debug.LogError("Content cannot be null or empty.");
                return false;
            }

            try {
                data = DeserializeContent<T>(content);
                return data != null;
            }
            catch (Exception ex) { Debug.LogError($"Failed to deserialize content: {ex.Message}"); }
            return false;
        }
        #endregion

        #region Protected methods
        /// <summary>Converts <paramref name="data"/> into its string representation.</summary>
        /// <typeparam name="T">The type of the value to serialize.</typeparam>
        /// <param name="data">The value to serialize.</param>
        protected abstract string SerializeContent<T>(T data);

        /// <summary>Parses <paramref name="content"/> back into a value of type <typeparamref name="T"/>.</summary>
        /// <typeparam name="T">The target type to deserialize into.</typeparam>
        /// <param name="content">The serialized content to parse.</param>
        protected abstract T DeserializeContent<T>(string content);
        #endregion
    }
}
