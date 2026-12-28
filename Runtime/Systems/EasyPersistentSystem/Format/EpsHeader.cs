using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format {
    /// <summary>
    /// Fixed-size header that opens every container. It identifies the format, locates and validates the
    /// current index, and carries the generation counter that marks the latest confirmed state. The header is
    /// serialized little-endian and zero-padded to <see cref="EpsConstants.HEADER_SIZE"/>; a CRC32 over the
    /// preceding bytes protects it against corruption.
    /// </summary>
    internal readonly struct EpsHeader {
        private static readonly byte[] magicBytes = Encoding.ASCII.GetBytes(EpsConstants.MAGIC);

        /// <summary>Version of the physical format this container was written with.</summary>
        public int FormatVersion { get; }

        /// <summary>Monotonically increasing counter identifying the latest confirmed generation.</summary>
        public long Generation { get; }

        /// <summary>Absolute offset where the current index begins.</summary>
        public long IndexOffset { get; }

        /// <summary>Size, in bytes, of the current index.</summary>
        public int IndexLength { get; }

        /// <summary>CRC32 of the current index bytes, used to validate it before it is parsed.</summary>
        public uint IndexChecksum { get; }

        /// <summary>Whether a key has been replaced or deleted since the last compaction, so the container has obsolete blocks.</summary>
        public bool ShouldCompact { get; }

        /// <summary>Creates a header from its individual fields.</summary>
        /// <param name="formatVersion">Physical format version.</param>
        /// <param name="generation">Generation counter of this state.</param>
        /// <param name="indexOffset">Absolute offset of the current index.</param>
        /// <param name="indexLength">Size of the current index in bytes.</param>
        /// <param name="indexChecksum">CRC32 of the current index bytes.</param>
        /// <param name="shouldCompact">Whether the container should be compacted.</param>
        public EpsHeader(int formatVersion, long generation, long indexOffset, int indexLength, uint indexChecksum, bool shouldCompact) {
            FormatVersion = formatVersion;
            Generation = generation;
            IndexOffset = indexOffset;
            IndexLength = indexLength;
            IndexChecksum = indexChecksum;
            ShouldCompact = shouldCompact;
        }

        #region Public methods
        /// <summary>Creates a header for the current <see cref="EpsConstants.FORMAT_VERSION"/>.</summary>
        /// <param name="generation">Generation counter of this state.</param>
        /// <param name="indexOffset">Absolute offset of the current index.</param>
        /// <param name="indexLength">Size of the current index in bytes.</param>
        /// <param name="indexChecksum">CRC32 of the current index bytes.</param>
        /// <param name="shouldCompact">Whether the container should be compacted.</param>
        public static EpsHeader Create(long generation, long indexOffset, int indexLength, uint indexChecksum, bool shouldCompact) {
            return new EpsHeader(EpsConstants.FORMAT_VERSION, generation, indexOffset, indexLength, indexChecksum, shouldCompact);
        }

        /// <summary>Serializes the header into a zero-padded <see cref="EpsConstants.HEADER_SIZE"/> buffer.</summary>
        public byte[] ToBytes() {
            var buffer = new byte[EpsConstants.HEADER_SIZE];
            using var memoryStream = new MemoryStream(buffer);
            using var writer = new BinaryWriter(memoryStream, Encoding.UTF8, true);

            writer.Write(magicBytes);
            writer.Write(FormatVersion);
            writer.Write(Generation);
            writer.Write(IndexOffset);
            writer.Write(IndexLength);
            writer.Write(IndexChecksum);
            writer.Write(ShouldCompact);

            var checksummedLength = (int)memoryStream.Position;
            writer.Write(Crc32.Compute(buffer, 0, checksummedLength));
            return buffer;
        }

        /// <summary>
        /// Parses a header from a buffer, validating the magic tag, the header checksum and the format version.
        /// Returns <c>false</c> on any mismatch or when the buffer is too small.
        /// </summary>
        /// <param name="bytes">Buffer holding at least <see cref="EpsConstants.HEADER_SIZE"/> bytes.</param>
        /// <param name="header">The parsed header when the method returns <c>true</c>; otherwise the default.</param>
        public static bool TryParse(byte[] bytes, out EpsHeader header) {
            header = default;

            if (bytes == null || bytes.Length < EpsConstants.HEADER_SIZE) {
                Debug.LogError("EPS header buffer is smaller than the fixed header size.");
                return false;
            }

            try {
                using var memoryStream = new MemoryStream(bytes);
                using var reader = new BinaryReader(memoryStream, Encoding.UTF8, true);

                var magic = reader.ReadBytes(magicBytes.Length);
                if (!MagicMatches(magic)) {
                    Debug.LogError("EPS header magic number does not match the expected format.");
                    return false;
                }

                var formatVersion = reader.ReadInt32();
                var generation = reader.ReadInt64();
                var indexOffset = reader.ReadInt64();
                var indexLength = reader.ReadInt32();
                var indexChecksum = reader.ReadUInt32();
                var shouldCompact = reader.ReadBoolean();

                var checksummedLength = (int)memoryStream.Position;
                var storedChecksum = reader.ReadUInt32();
                if (Crc32.Compute(bytes, 0, checksummedLength) != storedChecksum) {
                    Debug.LogError("EPS header checksum does not match; the header is corrupt.");
                    return false;
                }

                if (formatVersion != EpsConstants.FORMAT_VERSION) {
                    Debug.LogError($"EPS header format version '{formatVersion}' is not supported; expected '{EpsConstants.FORMAT_VERSION}'.");
                    return false;
                }

                header = new EpsHeader(formatVersion, generation, indexOffset, indexLength, indexChecksum, shouldCompact);
                return true;
            }
            catch (Exception ex) { Debug.LogError($"Failed to parse EPS header: {ex.Message}"); }
            return false;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Returns whether the candidate bytes match the format's magic tag.</summary>
        /// <param name="candidate">The bytes read from the start of the header.</param>
        private static bool MagicMatches(byte[] candidate) {
            if (candidate == null || candidate.Length != magicBytes.Length)
                return false;

            for (int i = 0; i < magicBytes.Length; i++)
                if (candidate[i] != magicBytes[i])
                    return false;

            return true;
        }
        #endregion
    }
}
