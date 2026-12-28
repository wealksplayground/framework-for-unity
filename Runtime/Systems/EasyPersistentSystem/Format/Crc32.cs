namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format {
    /// <summary>
    /// Standard CRC32 (polynomial <c>0xEDB88320</c>) with no external dependencies. Used to checksum the
    /// header, the index, and each data block so corruption can be detected before the bytes are trusted.
    /// </summary>
    internal static class Crc32 {
        private const uint POLYNOMIAL = 0xEDB88320;
        private static readonly uint[] table = BuildTable();

        #region Public methods
        /// <summary>Computes the CRC32 of the whole buffer.</summary>
        /// <param name="bytes">The buffer to checksum.</param>
        public static uint Compute(byte[] bytes) {
            return Compute(bytes, 0, bytes.Length);
        }

        /// <summary>Computes the CRC32 of a region of the buffer.</summary>
        /// <param name="bytes">The buffer to checksum.</param>
        /// <param name="offset">The index of the first byte to include.</param>
        /// <param name="length">The number of bytes to include.</param>
        public static uint Compute(byte[] bytes, int offset, int length) {
            uint crc = 0xFFFFFFFF;
            for (int i = 0; i < length; i++) {
                var index = (byte)(crc ^ bytes[offset + i]);
                crc = (crc >> 8) ^ table[index];
            }

            return crc ^ 0xFFFFFFFF;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Precomputes the 256-entry lookup table for the configured polynomial.</summary>
        private static uint[] BuildTable() {
            var lookup = new uint[256];
            for (uint i = 0; i < lookup.Length; i++) {
                var entry = i;
                for (int bit = 0; bit < 8; bit++) {
                    if ((entry & 1) == 1) entry = (entry >> 1) ^ POLYNOMIAL;
                    else entry >>= 1;
                }

                lookup[i] = entry;
            }

            return lookup;
        }
        #endregion
    }
}
