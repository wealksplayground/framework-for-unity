using System;
using System.IO;
using UnityEngine;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format;

namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.IO {
    /// <summary>
    /// Random-access reader for an EasyPersistent container stream. Validates the header, the index, and each
    /// block (offsets, lengths, and checksums) before returning any bytes, so callers never act on corrupt or
    /// out-of-bounds data.
    /// </summary>
    internal static class EpsFileReader {
        #region Public methods
        /// <summary>
        /// Returns whether the container never published a generation: it is empty, or its first save was
        /// interrupted before the header was written and the region is still zeroed. Nothing in it is recoverable.
        /// </summary>
        /// <param name="stream">The container stream positioned anywhere; it is seeked to the start.</param>
        public static bool IsUnpublished(FileStream stream) {
            var buffer = new byte[Math.Min(stream.Length, EpsConstants.HEADER_SIZE)];
            stream.Seek(0, SeekOrigin.Begin);
            return ReadExactly(stream, buffer) && Array.TrueForAll(buffer, value => value == 0);
        }

        /// <summary>Reads and validates the fixed header at offset 0. Returns <c>false</c> on a short or corrupt header.</summary>
        /// <param name="stream">The container stream positioned anywhere; it is seeked to the start.</param>
        /// <param name="header">The parsed header when the method returns <c>true</c>; otherwise the default.</param>
        public static bool TryReadHeader(FileStream stream, out EpsHeader header) {
            header = default;

            try {
                if (stream.Length < EpsConstants.HEADER_SIZE) {
                    Debug.LogError("EPS container is smaller than the fixed header size.");
                    return false;
                }

                var buffer = new byte[EpsConstants.HEADER_SIZE];
                stream.Seek(0, SeekOrigin.Begin);
                if (!ReadExactly(stream, buffer))
                    return false;

                return EpsHeader.TryParse(buffer, out header);
            }
            catch (Exception ex) { Debug.LogError($"Failed to read EPS header: {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Reads the index pointed to by the header, validating its region and checksum before parsing.
        /// Returns <c>false</c> on an invalid region, checksum mismatch, or malformed index.
        /// </summary>
        /// <param name="stream">The container stream.</param>
        /// <param name="header">The header that locates the index.</param>
        /// <param name="index">The parsed index when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        public static bool TryReadIndex(FileStream stream, EpsHeader header, out EpsIndex index) {
            index = null;

            try {
                if (!IsRegionValid(stream, header.IndexOffset, header.IndexLength)) {
                    Debug.LogError("EPS index region is out of bounds.");
                    return false;
                }

                var buffer = new byte[header.IndexLength];
                stream.Seek(header.IndexOffset, SeekOrigin.Begin);
                if (!ReadExactly(stream, buffer))
                    return false;

                if (Crc32.Compute(buffer) != header.IndexChecksum) {
                    Debug.LogError("EPS index checksum does not match; the index is corrupt.");
                    return false;
                }

                return EpsIndex.TryParse(buffer, out index);
            }
            catch (Exception ex) { Debug.LogError($"Failed to read EPS index: {ex.Message}"); }
            return false;
        }

        /// <summary>
        /// Reads a single data block, validating its region and checksum before returning its bytes. Returns
        /// <c>false</c> on an invalid region or checksum mismatch.
        /// </summary>
        /// <param name="stream">The container stream.</param>
        /// <param name="entry">The index entry that locates the block.</param>
        /// <param name="bytes">The block bytes when the method returns <c>true</c>; otherwise <c>null</c>.</param>
        public static bool TryReadBlock(FileStream stream, EpsIndexEntry entry, out byte[] bytes) {
            bytes = null;

            try {
                if (!IsRegionValid(stream, entry.StartOffset, entry.Length)) {
                    Debug.LogError($"EPS block region for key '{entry.Key}' is out of bounds.");
                    return false;
                }

                var buffer = new byte[entry.Length];
                stream.Seek(entry.StartOffset, SeekOrigin.Begin);
                if (!ReadExactly(stream, buffer))
                    return false;

                if (Crc32.Compute(buffer) != entry.Checksum) {
                    Debug.LogError($"EPS block checksum for key '{entry.Key}' does not match; the block is corrupt.");
                    return false;
                }

                bytes = buffer;
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to read EPS block for key '{entry.Key}': {ex.Message}"); }
            return false;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Returns whether a region sits inside the data area and within the stream bounds.</summary>
        /// <param name="stream">The container stream.</param>
        /// <param name="offset">Absolute start offset of the region.</param>
        /// <param name="length">Size of the region in bytes.</param>
        private static bool IsRegionValid(FileStream stream, long offset, int length) {
            return offset >= EpsConstants.HEADER_SIZE && length >= 0 && offset + length <= stream.Length;
        }

        /// <summary>Reads exactly <c>buffer.Length</c> bytes, failing if the stream ends early.</summary>
        /// <param name="stream">The stream to read from.</param>
        /// <param name="buffer">The buffer to fill.</param>
        private static bool ReadExactly(FileStream stream, byte[] buffer) {
            var totalRead = 0;
            while (totalRead < buffer.Length) {
                var read = stream.Read(buffer, totalRead, buffer.Length - totalRead);
                if (read <= 0) {
                    Debug.LogError("EPS stream ended before the expected number of bytes was read.");
                    return false;
                }

                totalRead += read;
            }

            return true;
        }
        #endregion
    }
}
