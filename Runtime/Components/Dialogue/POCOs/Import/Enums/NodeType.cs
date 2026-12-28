namespace WealksPlayground.Components.Dialogue.Runtime.Import.Enums {
    /// <summary>
    /// Kind of graph node carried by an imported dialogue. Values mirror the exporter's node type names so
    /// Newtonsoft resolves each one by name during deserialization.
    /// </summary>
    public enum NodeType {
        None,
        Starting,
        BooleanLiteral,
        IntegerLiteral,
        FloatLiteral,
        StringLiteral,
        LogicAnd,
        LogicOr,
        LogicXor,
        Equal,
        Difference,
        BiggerThan,
        BiggerEqualThan,
        LessEqualThan,
        LessThan,
        Event,
        Function,
        BoolBranch,
        ConditionalBranch,
        LocalizedDialogue,
        FreeTextDialogue,
        LocalizedDialogueOption,
        FreeTextDialogueOption,
        LocalizedOption,
        FreeTextOption,
        Subdialogue
    }
}
