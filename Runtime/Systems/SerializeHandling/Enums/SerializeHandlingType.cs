namespace WealksPlayground.Systems.SerializeHandling.Runtime.Enums {
    /// <summary>Identifies how an object graph is serialized. Use <see cref="None"/> as sentinel when no format is selected.</summary>
    public enum SerializeHandlingType {
        /// <summary>No format selected. Used as a default or invalid state.</summary>
        None = 0,
        /// <summary>JSON serialization via Newtonsoft.Json.</summary>
        Json = 1
    }
}
