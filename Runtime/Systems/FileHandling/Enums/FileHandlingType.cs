namespace WealksPlayground.Systems.FileHandling.Runtime.Enums {
    /// <summary>Identifies how a file is stored and read. Use <see cref="None"/> as sentinel when no format is selected.</summary>
    public enum FileHandlingType {
        /// <summary>No format selected. Used as a default or invalid state.</summary>
        None = 0,
        /// <summary>GZip-compressed JSON files.</summary>
        CompressedJson = 1,
        /// <summary>Plain, human-readable JSON files.</summary>
        PlainJson = 2
    }
}
