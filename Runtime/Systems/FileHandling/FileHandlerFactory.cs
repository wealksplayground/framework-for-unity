using WealksPlayground.Systems.FileHandling.Runtime.Enums;
using WealksPlayground.Systems.FileHandling.Runtime.FileHandling;

namespace WealksPlayground.Systems.FileHandling.Runtime {
    /// <summary>Creates the <see cref="FileHandler"/> implementation that matches a <see cref="FileHandlingType"/>.</summary>
    public static class FileHandlerFactory {
        /// <summary>
        /// Creates the handler for <paramref name="fileHandlingType"/>. Returns <c>false</c> and a <c>null</c>
        /// handler when the type is <see cref="FileHandlingType.None"/> or unsupported.
        /// </summary>
        /// <param name="fileHandlingType">The storage format to resolve.</param>
        /// <param name="fileHandler">The created handler, or <c>null</c> when the type is not supported.</param>
        public static bool TryCreate(FileHandlingType fileHandlingType, out FileHandler fileHandler) {
            fileHandler = fileHandlingType switch {
                FileHandlingType.PlainJson => new JsonFileHandler(),
                FileHandlingType.CompressedJson => new CompressedJsonFileHandler(),
                _ => null,
            };

            return fileHandler != null;
        }
    }
}
