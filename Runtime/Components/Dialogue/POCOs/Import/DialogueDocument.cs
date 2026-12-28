using System.Collections.Generic;
using UnityEngine.Scripting;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>
    /// Root of an exported dialogue file: the single dialogue graph plus every entity it references
    /// (actors, events, functions), its conditional branches, and the port-to-port relations, so the file
    /// is self-contained. Deserialized from the exporter output with Newtonsoft.
    /// </summary>
    [Preserve]
    public class DialogueDocument {
        [Preserve]
        public List<Actor> Actors { get; set; }
        [Preserve]
        public List<Event> Events { get; set; }
        [Preserve]
        public List<Function> Functions { get; set; }
        [Preserve]
        public List<Branch> Branches { get; set; }
        [Preserve]
        public List<Dialogue> Dialogues { get; set; }
        [Preserve]
        public List<Relation> Relations { get; set; }
    }
}
