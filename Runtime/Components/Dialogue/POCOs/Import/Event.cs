using System.Collections.Generic;
using UnityEngine.Scripting;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Event entity referenced by an event node, with the parameters mirroring its signature.</summary>
    [Preserve]
    public class Event {
        [Preserve]
        public int Id { get; set; }
        [Preserve]
        public string Name { get; set; }
        [Preserve]
        public List<Parameter> Parameters { get; set; }
    }
}
