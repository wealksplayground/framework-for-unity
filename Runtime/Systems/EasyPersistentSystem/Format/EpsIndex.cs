using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format {
    /// <summary>
    /// Ordered collection of the index entries that make up a container's current state. Keeps insertion
    /// order for stable listings and serialization, and a key lookup for resolution. Each generation of the
    /// file carries one complete index describing its current content.
    /// </summary>
    internal class EpsIndex {
        // Private variables
        private readonly List<EpsIndexEntry> entries;
        private readonly Dictionary<string, int> keyToPosition;

        /// <summary>The current entries, in insertion order.</summary>
        public IReadOnlyList<EpsIndexEntry> Entries => entries;

        /// <summary>The number of current entries.</summary>
        public int Count => entries.Count;

        /// <summary>Creates an empty index.</summary>
        public EpsIndex() {
            entries = new List<EpsIndexEntry>();
            keyToPosition = new Dictionary<string, int>();
        }

        #region Public methods
        /// <summary>Returns whether the index holds an entry for the given key.</summary>
        /// <param name="key">The key to look up.</param>
        public bool ContainsKey(string key) {
            return keyToPosition.ContainsKey(key);
        }

        /// <summary>Resolves the entry for a key.</summary>
        /// <param name="key">The key to resolve.</param>
        /// <param name="entry">The resolved entry when the method returns <c>true</c>; otherwise the default.</param>
        public bool TryGet(string key, out EpsIndexEntry entry) {
            if (keyToPosition.TryGetValue(key, out var position)) {
                entry = entries[position];
                return true;
            }

            entry = default;
            return false;
        }

        /// <summary>Adds a new entry or replaces the existing one for its key, preserving list order.</summary>
        /// <param name="entry">The entry to store.</param>
        public void AddOrReplace(EpsIndexEntry entry) {
            if (keyToPosition.TryGetValue(entry.Key, out var position)) {
                entries[position] = entry;
            } else {
                keyToPosition[entry.Key] = entries.Count;
                entries.Add(entry);
            }
        }

        /// <summary>Removes the entry for a key. Returns <c>false</c> when the key is not present.</summary>
        /// <param name="key">The key whose entry is removed.</param>
        public bool Remove(string key) {
            if (!keyToPosition.TryGetValue(key, out var position))
                return false;

            entries.RemoveAt(position);
            keyToPosition.Remove(key);
            for (int i = position; i < entries.Count; i++)
                keyToPosition[entries[i].Key] = i;

            return true;
        }

        /// <summary>Returns the current keys, in insertion order.</summary>
        public IReadOnlyList<string> GetKeys() {
            var keys = new List<string>(entries.Count);
            foreach (var entry in entries)
                keys.Add(entry.Key);

            return keys;
        }

        /// <summary>Serializes the index: int32 count, then per entry a length-prefixed UTF-8 key plus its metadata.</summary>
        public byte[] ToBytes() {
            using var memoryStream = new MemoryStream();
            using (var writer = new BinaryWriter(memoryStream, Encoding.UTF8, true)) {
                writer.Write(entries.Count);
                foreach (var entry in entries) {
                    var keyBytes = Encoding.UTF8.GetBytes(entry.Key);
                    writer.Write(keyBytes.Length);
                    writer.Write(keyBytes);
                    writer.Write(entry.StartOffset);
                    writer.Write(entry.Length);
                    writer.Write(entry.Checksum);
                }
            }

            return memoryStream.ToArray();
        }

        /// <summary>Parses an index previously produced by <see cref="ToBytes"/>. Returns <c>false</c> on malformed data.</summary>
        /// <param name="bytes">The serialized index bytes.</param>
        /// <param name="index">The parsed index when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        public static bool TryParse(byte[] bytes, out EpsIndex index) {
            index = null;

            try {
                var parsed = new EpsIndex();
                using var memoryStream = new MemoryStream(bytes);
                using var reader = new BinaryReader(memoryStream, Encoding.UTF8, true);

                var count = reader.ReadInt32();
                if (count < 0) {
                    Debug.LogError("EPS index has a negative entry count.");
                    return false;
                }

                for (int i = 0; i < count; i++) {
                    var keyLength = reader.ReadInt32();
                    if (keyLength < 0) {
                        Debug.LogError("EPS index has a negative key length.");
                        return false;
                    }

                    var key = Encoding.UTF8.GetString(reader.ReadBytes(keyLength));
                    var startOffset = reader.ReadInt64();
                    var length = reader.ReadInt32();
                    var checksum = reader.ReadUInt32();
                    parsed.AddOrReplace(new EpsIndexEntry(key, startOffset, length, checksum));
                }

                index = parsed;
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to parse EPS index: {ex.Message}"); }
            return false;
        }
        #endregion
    }
}
