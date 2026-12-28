using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.POCOs;
using WealksPlayground.Systems.SerializeHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime.SerializeHandling;

namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime {
    /// <summary>
    /// Autonomous, static persistence facade. Reads and writes only the blocks for the requested keys inside
    /// a per-container <c>.eps</c> file, using an append-only format with safe header publication and a
    /// generation-based index cache. Call <see cref="Initialize"/> once before any operation; every operation
    /// guards against an uninitialized system and returns a safe default when misused.
    /// </summary>
    public static class EasyPersistentSystem {
        // Private variables
        private static readonly Dictionary<string, EpsContainerStore> stores = new Dictionary<string, EpsContainerStore>(GetContainerComparer());
        private static readonly object storesLock = new object();
        private static SerializeHandler serializeHandler;
        private static string baseDirectory;
        private static bool isInitialized;

        /// <summary>Whether <see cref="Initialize"/> has been called successfully.</summary>
        public static bool IsInitialized => isInitialized;

        #region Public calls
        /// <summary>
        /// Initializes the system. Defaults the serializer to <see cref="JsonSerializeHandler"/> and the base
        /// directory to <c>persistentDataPath/EasyPersistent</c>. Logs a warning and no-ops if already initialized.
        /// </summary>
        /// <param name="serializeHandler">Serializer used for every payload; defaults to JSON when <c>null</c>.</param>
        /// <param name="baseDirectory">Directory that holds the container files; defaults to the persistent path when <c>null</c>.</param>
        public static void Initialize(SerializeHandler serializeHandler = null, string baseDirectory = null) {
            if (isInitialized) {
                Debug.LogWarning("EasyPersistentSystem has already been initialized.");
                return;
            }

            EasyPersistentSystem.serializeHandler = serializeHandler ?? new JsonSerializeHandler();
            EasyPersistentSystem.baseDirectory = baseDirectory ?? Path.Combine(Application.persistentDataPath, "EasyPersistent");
            isInitialized = true;
        }

        /// <summary>Serializes and stores a single value under a key in a container.</summary>
        /// <typeparam name="T">The type of the value to store.</typeparam>
        /// <param name="data">The value to store.</param>
        /// <param name="key">The key to store the value under.</param>
        /// <param name="container">The container that holds the key.</param>
        public static Task<bool> SaveAsync<T>(T data, string key, string container) {
            if (!EnsureInitialized() || !IsValidKey(key) || !TryGetStore(container, out var store))
                return Task.FromResult(false);

            return store.SaveAsync(key, data);
        }

        /// <summary>Serializes and stores every entry in a container as a single published generation.</summary>
        /// <param name="entries">The key-data pairs to store.</param>
        /// <param name="container">The container that holds the entries.</param>
        public static Task<bool> SaveBatchAsync(IEnumerable<EpsEntry> entries, string container) {
            if (!EnsureInitialized() || !TryGetStore(container, out var store))
                return Task.FromResult(false);

            if (entries == null) {
                Debug.LogError("Entries cannot be null.");
                return Task.FromResult(false);
            }

            return store.SaveBatchAsync(entries);
        }

        /// <summary>Loads and deserializes the value stored under a key. Returns <c>default</c> when it is missing or invalid.</summary>
        /// <typeparam name="T">The type to deserialize into.</typeparam>
        /// <param name="key">The key to load.</param>
        /// <param name="container">The container that holds the key.</param>
        public static Task<T> LoadAsync<T>(string key, string container) {
            if (!EnsureInitialized() || !IsValidKey(key) || !TryGetStore(container, out var store))
                return Task.FromResult<T>(default);

            return store.LoadAsync<T>(key);
        }

        /// <summary>Returns whether a key exists in a container's current state.</summary>
        /// <param name="key">The key to check.</param>
        /// <param name="container">The container to check.</param>
        public static Task<bool> ExistsAsync(string key, string container) {
            if (!EnsureInitialized() || !IsValidKey(key) || !TryGetStore(container, out var store))
                return Task.FromResult(false);

            return store.ExistsAsync(key);
        }

        /// <summary>Removes a key from a container. Returns <c>true</c> only if the key existed and was removed.</summary>
        /// <param name="key">The key to remove.</param>
        /// <param name="container">The container that holds the key.</param>
        public static Task<bool> DeleteAsync(string key, string container) {
            if (!EnsureInitialized() || !IsValidKey(key) || !TryGetStore(container, out var store))
                return Task.FromResult(false);

            return store.DeleteAsync(key);
        }

        /// <summary>Deletes a container file with all its keys. Returns <c>true</c> only if it existed and was deleted.</summary>
        /// <param name="container">The container to delete.</param>
        public static Task<bool> DeleteContainerAsync(string container) {
            if (!EnsureInitialized() || !TryGetStore(container, out var store))
                return Task.FromResult(false);

            return store.DeleteContainerAsync();
        }

        /// <summary>Returns the current keys of a container, or an empty list when it is missing or empty.</summary>
        /// <param name="container">The container to list.</param>
        public static Task<IReadOnlyList<string>> GetKeysAsync(string container) {
            if (!EnsureInitialized() || !TryGetStore(container, out var store))
                return Task.FromResult<IReadOnlyList<string>>(Array.Empty<string>());

            return store.GetKeysAsync();
        }

        /// <summary>Compacts a container, reclaiming the space of obsolete blocks and stale indices.</summary>
        /// <param name="container">The container to compact.</param>
        public static Task<bool> CompactAsync(string container) {
            if (!EnsureInitialized() || !TryGetStore(container, out var store))
                return Task.FromResult(false);

            return store.CompactAsync();
        }

        /// <summary>Compacts every container file found in the base directory.</summary>
        public static async Task<bool> CompactAllAsync() {
            if (!EnsureInitialized())
                return false;

            var allCompacted = true;
            foreach (var container in GetExistingContainerNames())
                if (!await CompactAsync(container).ConfigureAwait(false))
                    allCompacted = false;

            return allCompacted;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Guards every operation: logs and returns <c>false</c> when the system is not initialized.</summary>
        private static bool EnsureInitialized() {
            if (isInitialized)
                return true;

            Debug.LogError("EasyPersistentSystem has not been initialized. Call Initialize before using it.");
            return false;
        }

        /// <summary>Resolves (or lazily creates) the store for a container after validating its name.</summary>
        /// <param name="container">The container name to resolve.</param>
        /// <param name="store">The resolved store when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        private static bool TryGetStore(string container, out EpsContainerStore store) {
            store = null;
            if (!IsValidContainer(container))
                return false;

            lock (storesLock) {
                if (!stores.TryGetValue(container, out store)) {
                    var filePath = Path.Combine(baseDirectory, $"{container}.eps");
                    store = new EpsContainerStore(filePath, serializeHandler);
                    stores[container] = store;
                }
            }

            return true;
        }

        // Where the file system ignores case, "Save" and "save" are one file and must share one store and its lock.
        private static StringComparer GetContainerComparer() {
            var ignoresCase = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
            return ignoresCase ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        }

        // Clears persistent static state when entering Play Mode without Domain Reload, so each play session
        // initializes the system again.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnEnterPlayMode() {
            lock (storesLock)
                stores.Clear();

            serializeHandler = null;
            baseDirectory = null;
            isInitialized = false;
        }

        /// <summary>Returns the names (without extension) of every container file in the base directory.</summary>
        private static IReadOnlyList<string> GetExistingContainerNames() {
            var names = new List<string>();

            try {
                if (Directory.Exists(baseDirectory))
                    foreach (var file in Directory.GetFiles(baseDirectory, "*.eps"))
                        names.Add(Path.GetFileNameWithoutExtension(file));
            }
            catch (Exception ex) { Debug.LogError($"Failed to list EasyPersistent containers: {ex.Message}"); }
            return names;
        }

        /// <summary>Validates that a key is usable; logs and returns <c>false</c> when it is null or empty.</summary>
        /// <param name="key">The key to validate.</param>
        private static bool IsValidKey(string key) {
            if (!string.IsNullOrEmpty(key))
                return true;

            Debug.LogError("Key cannot be null or empty.");
            return false;
        }

        /// <summary>Validates that a container name maps to a single, legal file name.</summary>
        /// <param name="container">The container name to validate.</param>
        private static bool IsValidContainer(string container) {
            if (string.IsNullOrWhiteSpace(container)) {
                Debug.LogError("Container name cannot be null or empty.");
                return false;
            }

            if (container.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0) {
                Debug.LogError($"Container name '{container}' contains invalid file-name characters.");
                return false;
            }

            return true;
        }
        #endregion
    }
}
