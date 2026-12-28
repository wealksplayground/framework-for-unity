using System.Collections.Generic;
using UnityEngine.Scripting;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Dialogue graph being imported: its identity, metadata and the nodes that make up the graph.</summary>
    [Preserve]
    public class Dialogue {
        [Preserve]
        public int Id { get; set; }
        [Preserve]
        public string Name { get; set; }
        [Preserve]
        public string Description { get; set; }
        [Preserve]
        public List<Node> Nodes { get; set; }
    }
}
