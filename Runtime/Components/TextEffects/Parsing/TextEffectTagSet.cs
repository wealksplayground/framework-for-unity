using System;
using System.Collections.Generic;

namespace WealksPlayground.Components.TextEffects.Runtime.Parsing {
    /// <summary>
    /// Tags that the parser recognises, with the parameters each one accepts. Anything that is not registered
    /// here is left in the text for TextMeshPro.
    /// </summary>
    public sealed class TextEffectTagSet {
        internal const string APPEARANCE_TAG = "in";
        internal const string DISAPPEARANCE_TAG = "out";
        internal const string PAUSE_TAG = "pause";
        internal const string SPEED_TAG = "speed";

        // Private variables
        // Copied from TMPro.MarkupTag, which is internal to the TextMeshPro assembly
        private static readonly HashSet<string> NATIVE_TAGS = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "a", "action", "align", "allcaps", "alpha", "b", "br", "class", "color", "cr", "cspace", "font",
            "font-weight", "frac", "gradient", "i", "indent", "liga", "line-height", "line-indent", "link",
            "lowercase", "margin", "margin-left", "margin-right", "mark", "material", "mspace", "nbsp", "nobr",
            "noparse", "page", "pos", "rotate", "s", "scale", "shy", "size", "smallcaps", "space", "sprite", "style",
            "sub", "sup", "table", "td", "th", "tr", "u", "uppercase", "voffset", "width", "zwj", "zwsp"
        };
        private static readonly HashSet<string> RESERVED_TAGS = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            APPEARANCE_TAG, DISAPPEARANCE_TAG, PAUSE_TAG, SPEED_TAG
        };

        private readonly Dictionary<string, TagSchema> effects = new Dictionary<string, TagSchema>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, TagSchema> transitions = new Dictionary<string, TagSchema>(StringComparer.OrdinalIgnoreCase);

        #region Public methods
        /// <summary>
        /// Registers an effect tag. Returns <c>false</c> when the name is not valid, is already registered, or
        /// belongs to TextMeshPro or to the parser (<c>in</c>, <c>out</c>, <c>pause</c> and <c>speed</c>).
        /// </summary>
        /// <param name="tag">Name of the tag, case-insensitive.</param>
        /// <param name="parameterNames">Parameters that the tag accepts.</param>
        public bool TryAddEffect(string tag, params string[] parameterNames) {
            return IsValidName(tag)
                && !NATIVE_TAGS.Contains(tag)
                && !RESERVED_TAGS.Contains(tag)
                && effects.TryAdd(tag, new TagSchema(tag, parameterNames));
        }

        /// <summary>
        /// Registers a preset for the <c>in</c> and <c>out</c> tags. The timing parameters are always accepted
        /// and must not be listed. Returns <c>false</c> when the name is not valid or is already registered.
        /// </summary>
        /// <param name="preset">Name of the preset, case-insensitive.</param>
        /// <param name="parameterNames">Parameters that the preset accepts besides the timing ones.</param>
        public bool TryAddTransition(string preset, params string[] parameterNames) {
            return IsValidName(preset) && transitions.TryAdd(preset, new TagSchema(preset, parameterNames));
        }
        #endregion

        internal bool TryGetEffect(string tag, out TagSchema schema) {
            return effects.TryGetValue(tag, out schema);
        }

        internal bool TryGetTransition(string preset, out TagSchema schema) {
            return transitions.TryGetValue(preset, out schema);
        }

        #region Auxiliar functions
        private static bool IsValidName(string name) {
            var isValid = !string.IsNullOrEmpty(name);

            for (var i = 0; isValid && i < name.Length; i++)
                isValid = char.IsLetterOrDigit(name[i]) || name[i] == '-' || name[i] == '_';

            return isValid;
        }
        #endregion
    }
}
