namespace WealksPlayground.Components.Dialogue.Runtime.Import.Enums {
    /// <summary>Whether a port carries control flow or data. Mirrors the exporter's names for by-name deserialization.</summary>
    public enum PortKind {
        None,
        Flow,
        Data
    }
}
