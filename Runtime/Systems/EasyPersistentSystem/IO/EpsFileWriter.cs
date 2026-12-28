using System;
using System.IO;
using UnityEngine;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format;

namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.IO {
    /// <summary>
    /// Random-access writer for an EasyPersistent container stream. Appends immutable data blocks and fresh
    /// indices at the end of the file and rewrites the fixed header in place, supporting the append-only, safe
    /// publication strategy where the header is repointed only after the new content is on disk.
    /// </summary>
    internal static class EpsFileWriter {
        #region Public methods
        /// <summary>Appends a data block at the end of the stream and reports its location.</summary>
        /// <param name="stream">The container stream.</param>
        /// <param name="blockBytes">The serialized block to append.</param>
        /// <param name="startOffset">Absolute offset where the block was written.</param>
        /// <param name="length">Size of the written block in bytes.</param>
        public static bool TryAppendBlock(FileStream stream, byte[] blockBytes, out long startOffset, out int length) {
            startOffset = 0;
            length = 0;

            try {
                startOffset = stream.Seek(0, SeekOrigin.End);
                stream.Write(blockBytes, 0, blockBytes.Length);
                length = blockBytes.Length;
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to append EPS block: {ex.Message}"); }
            return false;
        }

        /// <summary>Serializes and appends the index at the end of the stream and reports its location and checksum.</summary>
        /// <param name="stream">The container stream.</param>
        /// <param name="index">The index to write.</param>
        /// <param name="indexOffset">Absolute offset where the index was written.</param>
        /// <param name="indexLength">Size of the written index in bytes.</param>
        /// <param name="indexChecksum">CRC32 of the written index bytes.</param>
        public static bool TryAppendIndex(FileStream stream, EpsIndex index, out long indexOffset, out int indexLength, out uint indexChecksum) {
            indexOffset = 0;
            indexLength = 0;
            indexChecksum = 0;

            try {
                var indexBytes = index.ToBytes();
                indexOffset = stream.Seek(0, SeekOrigin.End);
                stream.Write(indexBytes, 0, indexBytes.Length);
                indexLength = indexBytes.Length;
                indexChecksum = Crc32.Compute(indexBytes);
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to append EPS index: {ex.Message}"); }
            return false;
        }

        /// <summary>Rewrites the fixed header at offset 0, publishing the given generation and index location.</summary>
        /// <param name="stream">The container stream.</param>
        /// <param name="header">The header to write.</param>
        public static bool TryWriteHeader(FileStream stream, EpsHeader header) {
            try {
                var headerBytes = header.ToBytes();
                stream.Seek(0, SeekOrigin.Begin);
                stream.Write(headerBytes, 0, headerBytes.Length);
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to write EPS header: {ex.Message}"); }
            return false;
        }
        #endregion
    }
}
