using UnityEngine.Scripting;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Parameter of an event or function entity, carrying its name and declared type.</summary>
    [Preserve]
    public class Parameter {
        [Preserve]
        public string Name { get; set; }
        [Preserve]
        public ParameterType Type { get; set; }
    }
}
