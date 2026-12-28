namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format {
    /// <summary>
    /// One current entry of a container's index: the key it identifies plus the location, size, and checksum
    /// of the data block that holds its serialized content.
    /// </summary>
    internal readonly struct EpsIndexEntry {
        /// <summary>The key that identifies the stored value.</summary>
        public string Key { get; }

        /// <summary>Absolute offset, in bytes, where the value's data block starts inside the container.</summary>
        public long StartOffset { get; }

        /// <summary>Size, in bytes, of the value's data block.</summary>
        public int Length { get; }

        /// <summary>CRC32 of the data block, used to validate it before it is trusted on load.</summary>
        public uint Checksum { get; }

        /// <summary>Creates an index entry for a block at a known location.</summary>
        /// <param name="key">The key the block belongs to.</param>
        /// <param name="startOffset">Absolute offset where the block starts.</param>
        /// <param name="length">Size of the block in bytes.</param>
        /// <param name="checksum">CRC32 of the block bytes.</param>
        public EpsIndexEntry(string key, long startOffset, int length, uint checksum) {
            Key = key;
            StartOffset = startOffset;
            Length = length;
            Checksum = checksum;
        }
    }
}
