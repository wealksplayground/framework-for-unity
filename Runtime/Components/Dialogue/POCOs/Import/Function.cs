using System.Collections.Generic;
using UnityEngine.Scripting;
using WealksPlayground.Components.Dialogue.Runtime.Import.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Import {
    /// <summary>Function entity referenced by a function node, with its return type and parameter signature.</summary>
    [Preserve]
    public class Function {
        [Preserve]
        public int Id { get; set; }
        [Preserve]
        public string Name { get; set; }
        [Preserve]
        public FunctionReturnType ReturnType { get; set; }
        [Preserve]
        public List<Parameter> Parameters { get; set; }
    }
}
