using System.Collections.Generic;
using UnityEngine.Scripting;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Single graph node: its identity, type, the content it carries and the ports the relations connect.</summary>
    [Preserve]
    public class Node {
        [Preserve]
        public int Id { get; set; }
        [Preserve]
        public NodeType Type { get; set; }
        [Preserve]
        public NodeContent Content { get; set; }
        [Preserve]
        public List<Port> Ports { get; set; }
    }
}
