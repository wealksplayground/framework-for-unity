using System;
using System.Collections.Generic;

namespace WealksPlayground.Components.TextEffects.Runtime.POCOs {
    /// <summary>
    /// Text without the effect tags, plus everything those tags described. Every position refers to the UTF-16
    /// characters of <see cref="CleanText"/>, which still contains the native TextMeshPro tags.
    /// </summary>
    public sealed class TextEffectParseResult {
        internal static TextEffectParseResult Empty { get; } = new TextEffectParseResult(string.Empty, Array.Empty<EffectRange>(), Array.Empty<TextPause>(), Array.Empty<TextSpeed>(), null, null, Array.Empty<string>());

        /// <summary>Text to hand over to TextMeshPro.</summary>
        public string CleanText { get; }
        /// <summary>Ranges of the effects, in the order their tags open.</summary>
        public IReadOnlyList<EffectRange> Ranges { get; }
        /// <summary>Pauses, in the order they appear in the text.</summary>
        public IReadOnlyList<TextPause> Pauses { get; }
        /// <summary>Changes of pace, in the order they appear in the text.</summary>
        public IReadOnlyList<TextSpeed> Speeds { get; }
        /// <summary>Transition of the appearance, or <c>null</c> when it is instantaneous.</summary>
        public TransitionTag Appearance { get; }
        /// <summary>Transition of the exit, or <c>null</c> when it is instantaneous.</summary>
        public TransitionTag Disappearance { get; }
        /// <summary>Mistakes found in the tags, ready to be logged.</summary>
        public IReadOnlyList<string> Warnings { get; }

        internal TextEffectParseResult(string cleanText, IReadOnlyList<EffectRange> ranges, IReadOnlyList<TextPause> pauses,
            IReadOnlyList<TextSpeed> speeds, TransitionTag appearance, TransitionTag disappearance, IReadOnlyList<string> warnings) {
            CleanText = cleanText;
            Ranges = ranges;
            Pauses = pauses;
            Speeds = speeds;
            Appearance = appearance;
            Disappearance = disappearance;
            Warnings = warnings;
        }
    }
}
