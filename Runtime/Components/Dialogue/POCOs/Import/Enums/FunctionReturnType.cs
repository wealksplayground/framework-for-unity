namespace WealksPlayground.Components.Dialogue.Runtime.Import.Enums {
    /// <summary>
    /// Value a function entity returns. Mirrors the exporter's names and underlying values so Newtonsoft
    /// resolves each one by name during deserialization.
    /// </summary>
    public enum FunctionReturnType {
        Boolean = 1,
        Integer = 2,
        String = 3,
        Float = 4
    }
}
