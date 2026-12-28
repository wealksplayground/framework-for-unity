using UnityEngine.Scripting;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>User-defined branch of a conditional branch node: the routing value and the flow output it drives.</summary>
    [Preserve]
    public class Branch {
        [Preserve]
        public int Id { get; set; }
        [Preserve]
        public int NodeId { get; set; }
        [Preserve]
        public int Value { get; set; }
        [Preserve]
        public string Name { get; set; }
        [Preserve]
        public int OutputPortId { get; set; }
    }
}
