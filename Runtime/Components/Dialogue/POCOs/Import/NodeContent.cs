using System.Collections.Generic;
using UnityEngine.Scripting;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>
    /// Union of every piece of content a node may carry; only the fields that apply to the node are present,
    /// the rest stay null (the exporter omits them). Nullable fields double as presence flags.
    /// </summary>
    [Preserve]
    public class NodeContent {
        [Preserve]
        public int? ActorId { get; set; }
        [Preserve]
        public ImportMoodType? Mood { get; set; }
        [Preserve]
        public string Section { get; set; }
        [Preserve]
        public string Label { get; set; }
        [Preserve]
        public string FreeText { get; set; }
        [Preserve]
        public int? ValueInteger { get; set; }
        [Preserve]
        public bool? ValueBoolean { get; set; }
        [Preserve]
        public float? ValueFloat { get; set; }
        [Preserve]
        public string ValueString { get; set; }
        [Preserve]
        public int? EntityId { get; set; }
        [Preserve]
        public int? TargetDialogueId { get; set; }
        [Preserve]
        public string TargetDialogueName { get; set; }
        [Preserve]
        public List<ParameterValue> ParameterValues { get; set; }
    }
}
