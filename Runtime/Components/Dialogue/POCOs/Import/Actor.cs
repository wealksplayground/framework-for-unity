using UnityEngine.Scripting;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Actor referenced by a dialogue node, embedded so the file is self-contained.</summary>
    [Preserve]
    public class Actor {
        [Preserve]
        public int Id { get; set; }
        [Preserve]
        public string Name { get; set; }
    }
}
