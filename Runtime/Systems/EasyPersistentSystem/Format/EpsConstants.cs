namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.Format {
    /// <summary>
    /// Fixed physical constants shared by the EasyPersistent file format. The physical format version is kept
    /// independent of the logical version of the serialized payloads.
    /// </summary>
    internal static class EpsConstants {
        /// <summary>ASCII tag written at the very start of every container so the format can be recognized.</summary>
        public const string MAGIC = "WPEP";

        /// <summary>Version of the physical file format. Bumped only when the on-disk layout changes.</summary>
        public const int FORMAT_VERSION = 1;

        /// <summary>Fixed size, in bytes, of the header region that opens every container.</summary>
        public const int HEADER_SIZE = 64;
    }
}
