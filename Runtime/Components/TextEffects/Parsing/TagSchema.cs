using System;
using System.Collections.Generic;

namespace WealksPlayground.Components.TextEffects.Runtime.Parsing {
    internal sealed class TagSchema {
        public string Name { get; }

        // Private variables
        private readonly HashSet<string> parameterNames;

        public TagSchema(string name, IEnumerable<string> parameterNames) {
            Name = name;
            this.parameterNames = new HashSet<string>(parameterNames, StringComparer.OrdinalIgnoreCase);
        }

        #region Public methods
        public bool HasParameter(string name) {
            return parameterNames.Contains(name);
        }
        #endregion
    }
}
