using WealksPlayground.Systems.SerializeHandling.Runtime.Enums;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

namespace WealksPlayground.Systems.SerializeHandling.Runtime {
    /// <summary>Creates the <see cref="SerializeHandler"/> implementation that matches a <see cref="SerializeHandlingType"/>.</summary>
    public static class SerializeHandlerFactory {
        /// <summary>
        /// Creates the handler for <paramref name="serializeHandlingType"/>. Returns <c>false</c> and a
        /// <c>null</c> handler when the type is <see cref="SerializeHandlingType.None"/> or unsupported.
        /// </summary>
        /// <param name="serializeHandlingType">The serialization format to resolve.</param>
        /// <param name="serializeHandler">The created handler, or <c>null</c> when the type is not supported.</param>
        public static bool TryCreate(SerializeHandlingType serializeHandlingType, out SerializeHandler serializeHandler) {
            serializeHandler = serializeHandlingType switch {
                SerializeHandlingType.Json => new JsonSerializeHandler(),
                _ => null,
            };

            return serializeHandler != null;
        }
    }
}
