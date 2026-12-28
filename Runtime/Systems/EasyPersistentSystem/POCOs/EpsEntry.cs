namespace WealksPlayground.Systems.EasyPersistentSystem.Runtime.POCOs {
    /// <summary>
    /// A single key-data pair for a batch write. The data is kept as <see cref="object"/> because each value
    /// is deserialized back into its concrete type on load, so the batch can mix heterogeneous payloads.
    /// </summary>
    public class EpsEntry {
        /// <summary>The key that identifies the value within its container.</summary>
        public string Key { get; }

        /// <summary>The value to serialize and store.</summary>
        public object Data { get; }

        /// <summary>Creates a batch entry.</summary>
        /// <param name="key">The key the value is stored under.</param>
        /// <param name="data">The value to store.</param>
        public EpsEntry(string key, object data) {
            Key = key;
            Data = data;
        }
    }
}
