using UnityEngine.Scripting;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Directed link between two ports, from an output to an input.</summary>
    [Preserve]
    public class Relation {
        [Preserve]
        public int OutputPortId { get; set; }
        [Preserve]
        public int InputPortId { get; set; }
    }
}
