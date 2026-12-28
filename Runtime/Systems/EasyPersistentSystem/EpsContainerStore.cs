using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.IO;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.POCOs;
using WealksPlayground.Systems.SerializeHandling.Runtime;

namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime {
    /// <summary>
    /// Owns a single EasyPersistent container file. Serializes payloads through the configured
    /// <see cref="SerializeHandler"/>, writes them append-only with a safe publication of the header, and
    /// serves reads from a generation-validated in-memory index cache. A <see cref="SemaphoreSlim"/>
    /// serializes writes and compactions; reads work on a coherent index snapshot without blocking them.
    /// </summary>
    internal class EpsContainerStore {
        // Private variables
        private readonly string filePath;
        private readonly SerializeHandler serializeHandler;
        private readonly SemaphoreSlim writeLock;
        private readonly object cacheLock;
        private EpsHeader cachedHeader;
        private EpsIndex cachedIndex;
        private bool hasCache;
        // Generation of the last deleted file. The next file continues from it: starting again would repeat a
        // generation, and a read in progress could take the old index as the one of the new file.
        private long deletedGeneration;

        /// <summary>Creates a store bound to a container file path and a serializer.</summary>
        /// <param name="filePath">Absolute path to the container's <c>.eps</c> file.</param>
        /// <param name="serializeHandler">Serializer used for every payload in this container.</param>
        internal EpsContainerStore(string filePath, SerializeHandler serializeHandler) {
            this.filePath = filePath;
            this.serializeHandler = serializeHandler;
            writeLock = new SemaphoreSlim(1, 1);
            cacheLock = new object();
        }

        #region Public calls
        /// <summary>Serializes and stores a single value under a key. Returns <c>false</c> if serialization or the write fails.</summary>
        /// <typeparam name="T">The type of the value to store.</typeparam>
        /// <param name="key">The key to store the value under.</param>
        /// <param name="data">The value to store.</param>
        public async Task<bool> SaveAsync<T>(string key, T data) {
            if (!TrySerialize(data, out var blockBytes))
                return false;

            var blocks = new List<(string key, byte[] bytes)>(1) { (key, blockBytes) };
            return await WriteBlocksLockedAsync(blocks).ConfigureAwait(false);
        }

        /// <summary>
        /// Serializes and stores every entry as a single published generation. If any entry fails to
        /// serialize the whole batch is aborted before any physical write. Returns <c>false</c> on failure.
        /// </summary>
        /// <param name="entries">The key-data pairs to store.</param>
        public async Task<bool> SaveBatchAsync(IEnumerable<EpsEntry> entries) {
            if (!TrySerializeEntries(entries, out var blocks))
                return false;

            if (blocks.Count == 0)
                return true;

            return await WriteBlocksLockedAsync(blocks).ConfigureAwait(false);
        }

        /// <summary>Loads and deserializes the value stored under a key. Returns <c>default</c> when it is missing or fails validation.</summary>
        /// <typeparam name="T">The type to deserialize into.</typeparam>
        /// <param name="key">The key to load.</param>
        public async Task<T> LoadAsync<T>(string key) {
            return await Task.Run(() => {
                if (!TryReadBlockBytes(key, out var blockBytes))
                    return default;

                var content = Encoding.UTF8.GetString(blockBytes);
                return serializeHandler.TryDeserialize<T>(content, out var data) ? data : default;
            }).ConfigureAwait(false);
        }

        /// <summary>Returns whether a key exists in the container's current state.</summary>
        /// <param name="key">The key to check.</param>
        public async Task<bool> ExistsAsync(string key) {
            return await Task.Run(() => {
                if (!TryReadIndexSnapshot(out var index))
                    return false;

                return index.ContainsKey(key);
            }).ConfigureAwait(false);
        }

        /// <summary>Removes a key from the container. Returns <c>true</c> only if the key existed and was removed.</summary>
        /// <param name="key">The key to remove.</param>
        public async Task<bool> DeleteAsync(string key) {
            await writeLock.WaitAsync().ConfigureAwait(false);
            try {
                return await Task.Run(() => DeleteKey(key)).ConfigureAwait(false);
            }
            finally { writeLock.Release(); }
        }

        /// <summary>Deletes the container file with all its keys. Returns <c>true</c> only if it existed and was deleted.</summary>
        public async Task<bool> DeleteContainerAsync() {
            await writeLock.WaitAsync().ConfigureAwait(false);
            try {
                return await Task.Run(DeleteContainer).ConfigureAwait(false);
            }
            finally { writeLock.Release(); }
        }

        /// <summary>Returns the current keys in insertion order, or an empty list when the container is missing or empty.</summary>
        public async Task<IReadOnlyList<string>> GetKeysAsync() {
            return await Task.Run(() => {
                if (!TryReadIndexSnapshot(out var index))
                    return (IReadOnlyList<string>)Array.Empty<string>();

                return index.GetKeys();
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// Rebuilds the container keeping only current blocks, reclaiming the space of obsolete blocks and
        /// stale indices. No-ops and returns <c>true</c> when the header does not request compaction.
        /// </summary>
        public async Task<bool> CompactAsync() {
            await writeLock.WaitAsync().ConfigureAwait(false);
            try {
                return await Task.Run(Compact).ConfigureAwait(false);
            }
            finally { writeLock.Release(); }
        }
        #endregion

        #region Private methods
        /// <summary>Takes the write lock and runs the append-only publication of a set of blocks off the main thread.</summary>
        /// <param name="blocks">The already-serialized blocks to publish.</param>
        private async Task<bool> WriteBlocksLockedAsync(List<(string key, byte[] bytes)> blocks) {
            await writeLock.WaitAsync().ConfigureAwait(false);
            try {
                return await Task.Run(() => WriteBlocks(blocks)).ConfigureAwait(false);
            }
            finally { writeLock.Release(); }
        }

        /// <summary>
        /// Appends the blocks and a fresh index at the end of the file, then repoints the header to publish a
        /// new generation. The data and index are flushed before the header is rewritten, so an interruption
        /// leaves the previous confirmed generation intact.
        /// </summary>
        /// <param name="blocks">The serialized blocks to append.</param>
        private bool WriteBlocks(List<(string key, byte[] bytes)> blocks) {
            try {
                EnsureDirectoryExists();
                using var stream = OpenReadWrite();

                EpsIndex index;
                long generation;
                bool shouldCompact;
                if (EpsFileReader.IsUnpublished(stream)) {
                    index = new EpsIndex();
                    generation = deletedGeneration;
                    shouldCompact = false;
                    stream.SetLength(0);
                    stream.SetLength(EpsConstants.HEADER_SIZE);
                } else if (EpsFileReader.TryReadHeader(stream, out var header) && EpsFileReader.TryReadIndex(stream, header, out index)) {
                    generation = header.Generation;
                    shouldCompact = header.ShouldCompact;
                } else {
                    Debug.LogError($"Cannot write to container '{GetContainerName()}': the file is unreadable or corrupt.");
                    return false;
                }

                foreach (var (key, bytes) in blocks) {
                    if (!EpsFileWriter.TryAppendBlock(stream, bytes, out var offset, out var length))
                        return false;

                    // Replacing a key leaves its previous block behind, so the container will need compaction.
                    if (index.ContainsKey(key))
                        shouldCompact = true;

                    index.AddOrReplace(new EpsIndexEntry(key, offset, length, Crc32.Compute(bytes)));
                }

                return PublishGeneration(stream, index, generation, shouldCompact);
            }
            catch (Exception ex) { Debug.LogError($"Failed to write container '{GetContainerName()}': {ex.Message}"); }
            return false;
        }

        /// <summary>Removes a key following the publication flow without appending a data block.</summary>
        /// <param name="key">The key to remove.</param>
        private bool DeleteKey(string key) {
            try {
                if (!File.Exists(filePath))
                    return false;

                using var stream = OpenReadWrite();
                if (stream.Length == 0)
                    return false;

                if (!EpsFileReader.TryReadHeader(stream, out var header) || !EpsFileReader.TryReadIndex(stream, header, out var index)) {
                    Debug.LogError($"Cannot delete from container '{GetContainerName()}': the file is unreadable or corrupt.");
                    return false;
                }

                if (!index.Remove(key))
                    return false;

                // Dropping a key leaves its block behind, so the container will need compaction.
                return PublishGeneration(stream, index, header.Generation, true);
            }
            catch (Exception ex) { Debug.LogError($"Failed to delete key '{key}' from container '{GetContainerName()}': {ex.Message}"); }
            return false;
        }

        /// <summary>Deletes the container file, also when it is corrupt, and the temp file of an interrupted compaction.</summary>
        private bool DeleteContainer() {
            try {
                TryDeleteFile(GetTempPath());
                if (!File.Exists(filePath))
                    return false;

                using (var stream = OpenRead())
                    if (!EpsFileReader.IsUnpublished(stream) && EpsFileReader.TryReadHeader(stream, out var header))
                        deletedGeneration = header.Generation;

                File.Delete(filePath);
                InvalidateCache();
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to delete container '{GetContainerName()}': {ex.Message}"); }
            return false;
        }

        /// <summary>Appends the new index, flushes, rewrites the header to the next generation, flushes, and caches the state.</summary>
        /// <param name="stream">The open container stream.</param>
        /// <param name="index">The index to publish.</param>
        /// <param name="generation">The current generation to advance from.</param>
        /// <param name="shouldCompact">Whether the published header should flag the container for compaction.</param>
        private bool PublishGeneration(FileStream stream, EpsIndex index, long generation, bool shouldCompact) {
            if (!EpsFileWriter.TryAppendIndex(stream, index, out var indexOffset, out var indexLength, out var indexChecksum))
                return false;

            // Safe publication: the new blocks and index must be fully on disk before the header is repointed,
            // so an interruption before the header write recovers the last valid generation.
            stream.Flush(true);

            var newHeader = EpsHeader.Create(generation + 1, indexOffset, indexLength, indexChecksum, shouldCompact);
            if (!EpsFileWriter.TryWriteHeader(stream, newHeader))
                return false;

            stream.Flush(true);
            UpdateCache(newHeader, index);
            return true;
        }

        /// <summary>Rebuilds the container into a temp file with only current blocks, validates it, and atomically replaces the original.</summary>
        private bool Compact() {
            try {
                if (!File.Exists(filePath))
                    return true;

                var tempPath = GetTempPath();
                using (var stream = OpenRead()) {
                    if (stream.Length == 0)
                        return true;

                    if (!EpsFileReader.TryReadHeader(stream, out var header) || !EpsFileReader.TryReadIndex(stream, header, out var index)) {
                        Debug.LogError($"Cannot compact container '{GetContainerName()}': the file is unreadable or corrupt.");
                        return false;
                    }

                    if (!header.ShouldCompact)
                        return true;

                    if (!RebuildInto(tempPath, stream, index, header.Generation + 1)) {
                        TryDeleteFile(tempPath);
                        return false;
                    }
                }

                if (!ValidateContainer(tempPath)) {
                    TryDeleteFile(tempPath);
                    return false;
                }

                if (!TryReplaceFile(tempPath, filePath)) {
                    TryDeleteFile(tempPath);
                    return false;
                }

                InvalidateCache();
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to compact container '{GetContainerName()}': {ex.Message}"); }
            return false;
        }

        /// <summary>Copies every current block into a fresh container at <paramref name="tempPath"/>, updating offsets.</summary>
        /// <param name="tempPath">Destination path for the rebuilt container.</param>
        /// <param name="sourceStream">The original container stream to read live blocks from.</param>
        /// <param name="sourceIndex">The current index of the original container.</param>
        /// <param name="newGeneration">The generation to stamp on the rebuilt header.</param>
        private bool RebuildInto(string tempPath, FileStream sourceStream, EpsIndex sourceIndex, long newGeneration) {
            using var tempStream = new FileStream(tempPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
            tempStream.SetLength(EpsConstants.HEADER_SIZE);

            var newIndex = new EpsIndex();
            foreach (var entry in sourceIndex.Entries) {
                if (!EpsFileReader.TryReadBlock(sourceStream, entry, out var bytes))
                    return false;

                if (!EpsFileWriter.TryAppendBlock(tempStream, bytes, out var offset, out var length))
                    return false;

                newIndex.AddOrReplace(new EpsIndexEntry(entry.Key, offset, length, entry.Checksum));
            }

            if (!EpsFileWriter.TryAppendIndex(tempStream, newIndex, out var indexOffset, out var indexLength, out var indexChecksum))
                return false;

            tempStream.Flush(true);

            var newHeader = EpsHeader.Create(newGeneration, indexOffset, indexLength, indexChecksum, false);
            if (!EpsFileWriter.TryWriteHeader(tempStream, newHeader))
                return false;

            tempStream.Flush(true);
            return true;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Reads a block by key from a coherent index snapshot, validating its checksum.</summary>
        /// <param name="key">The key whose block is read.</param>
        /// <param name="bytes">The validated block bytes when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        private bool TryReadBlockBytes(string key, out byte[] bytes) {
            bytes = null;

            if (!File.Exists(filePath))
                return false;

            try {
                using var stream = OpenRead();
                if (stream.Length == 0)
                    return false;

                if (!TryGetCoherentIndex(stream, out _, out var index))
                    return false;

                if (!index.TryGet(key, out var entry))
                    return false;

                return EpsFileReader.TryReadBlock(stream, entry, out bytes);
            }
            catch (Exception ex) { Debug.LogError($"Failed to read key '{key}' from container '{GetContainerName()}': {ex.Message}"); }
            return false;
        }

        /// <summary>Reads a coherent index snapshot for index-only operations (existence and listing).</summary>
        /// <param name="index">The current index when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        private bool TryReadIndexSnapshot(out EpsIndex index) {
            index = null;

            if (!File.Exists(filePath))
                return false;

            try {
                using var stream = OpenRead();
                if (stream.Length == 0)
                    return false;

                return TryGetCoherentIndex(stream, out _, out index);
            }
            catch (Exception ex) { Debug.LogError($"Failed to read index of container '{GetContainerName()}': {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Returns the index for the stream's current generation, reusing the cached snapshot when the
        /// on-disk generation matches and reloading it otherwise.
        /// </summary>
        /// <param name="stream">The container stream to read the header from.</param>
        /// <param name="header">The validated header when the method returns <c>true</c>; otherwise the default.</param>
        /// <param name="index">The coherent index when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        private bool TryGetCoherentIndex(FileStream stream, out EpsHeader header, out EpsIndex index) {
            index = null;
            if (!EpsFileReader.TryReadHeader(stream, out header))
                return false;

            lock (cacheLock) {
                if (hasCache && cachedHeader.Generation == header.Generation) {
                    index = cachedIndex;
                    return true;
                }
            }

            if (!EpsFileReader.TryReadIndex(stream, header, out index))
                return false;

            UpdateCache(header, index);
            return true;
        }

        /// <summary>Validates a container by reading its header, index, and every block (checksums included).</summary>
        /// <param name="path">Path to the container to validate.</param>
        private bool ValidateContainer(string path) {
            try {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.None);
                if (!EpsFileReader.TryReadHeader(stream, out var header) || !EpsFileReader.TryReadIndex(stream, header, out var index))
                    return false;

                foreach (var entry in index.Entries)
                    if (!EpsFileReader.TryReadBlock(stream, entry, out _))
                        return false;

                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to validate container '{GetContainerName()}': {ex.Message}"); }
            return false;
        }

        /// <summary>Serializes a value into UTF-8 block bytes. Returns <c>false</c> when serialization fails.</summary>
        /// <typeparam name="T">The type of the value to serialize.</typeparam>
        /// <param name="data">The value to serialize.</param>
        /// <param name="bytes">The serialized block bytes when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        private bool TrySerialize<T>(T data, out byte[] bytes) {
            bytes = null;
            if (!serializeHandler.TrySerialize(data, out var content))
                return false;

            bytes = Encoding.UTF8.GetBytes(content);
            return true;
        }

        /// <summary>Serializes every batch entry up front so a failure aborts before any physical write.</summary>
        /// <param name="entries">The batch entries to serialize.</param>
        /// <param name="blocks">The serialized blocks when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        private bool TrySerializeEntries(IEnumerable<EpsEntry> entries, out List<(string key, byte[] bytes)> blocks) {
            blocks = new List<(string key, byte[] bytes)>();

            foreach (var entry in entries) {
                if (entry == null || string.IsNullOrEmpty(entry.Key)) {
                    Debug.LogError("Batch entry and its key cannot be null or empty.");
                    blocks = null;
                    return false;
                }

                if (!serializeHandler.TrySerialize(entry.Data, out var content)) {
                    blocks = null;
                    return false;
                }

                blocks.Add((entry.Key, Encoding.UTF8.GetBytes(content)));
            }

            return true;
        }

        /// <summary>Stores the latest header and index as the cached snapshot.</summary>
        /// <param name="header">The header to cache.</param>
        /// <param name="index">The index to cache.</param>
        private void UpdateCache(EpsHeader header, EpsIndex index) {
            lock (cacheLock) {
                cachedHeader = header;
                cachedIndex = index;
                hasCache = true;
            }
        }

        /// <summary>Drops the cached snapshot so the next read reloads from disk.</summary>
        private void InvalidateCache() {
            lock (cacheLock) {
                cachedIndex = null;
                hasCache = false;
            }
        }

        /// <summary>Opens the container for read/write, creating it when missing, and allowing shared access.</summary>
        private FileStream OpenReadWrite() {
            return new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete);
        }

        /// <summary>Opens the container for reading, allowing concurrent access from writers and compaction.</summary>
        private FileStream OpenRead() {
            return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        }

        /// <summary>Creates the directory that holds the container file when it is missing.</summary>
        private void EnsureDirectoryExists() {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
        }

        /// <summary>Returns the path of the temp file that a compaction builds.</summary>
        private string GetTempPath() {
            return $"{filePath}.tmp";
        }

        /// <summary>Returns the container's leaf name (without extension) for log messages.</summary>
        private string GetContainerName() {
            return Path.GetFileNameWithoutExtension(filePath);
        }

        /// <summary>Replaces the target with the temp file, falling back to a move when the target is absent.</summary>
        /// <param name="tempPath">The rebuilt file to promote.</param>
        /// <param name="targetPath">The original file to replace.</param>
        private static bool TryReplaceFile(string tempPath, string targetPath) {
            try {
                if (File.Exists(targetPath))
                    File.Replace(tempPath, targetPath, null);
                else
                    File.Move(tempPath, targetPath);

                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to replace container file: {ex.Message}"); }
            return false;
        }

        /// <summary>Deletes a file if present, swallowing and logging any error.</summary>
        /// <param name="path">The file to delete.</param>
        private static void TryDeleteFile(string path) {
            try {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception ex) { Debug.LogError($"Failed to delete temporary file '{path}': {ex.Message}"); }
        }
        #endregion
    }
}
