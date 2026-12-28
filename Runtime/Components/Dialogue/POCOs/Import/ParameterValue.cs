using UnityEngine.Scripting;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>
    /// Single typed value a node holds for one of its entity parameters, kept at the parameter position.
    /// Only the field matching the parameter type is present; the rest stay null.
    /// </summary>
    [Preserve]
    public class ParameterValue {
        [Preserve]
        public int Position { get; set; }
        [Preserve]
        public int? ValueInteger { get; set; }
        [Preserve]
        public bool? ValueBoolean { get; set; }
        [Preserve]
        public float? ValueFloat { get; set; }
        [Preserve]
        public string ValueString { get; set; }
    }
}
