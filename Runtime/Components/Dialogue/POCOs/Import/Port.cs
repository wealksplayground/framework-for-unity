using UnityEngine.Scripting;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Connection point of a node, identifying the endpoints the relations reference.</summary>
    [Preserve]
    public class Port {
        [Preserve]
        public int Id { get; set; }
        [Preserve]
        public int Position { get; set; }
        [Preserve]
        public PortDirectionType Direction { get; set; }
        [Preserve]
        public PortKind Kind { get; set; }
    }
}
