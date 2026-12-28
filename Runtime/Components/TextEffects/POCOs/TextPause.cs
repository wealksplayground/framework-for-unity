namespace WealksPlayground.Components.TextEffects.Runtime.POCOs {
    /// <summary>Wait that delays the appearance of every character from a position of the clean text onwards.</summary>
    public readonly struct TextPause {
        /// <summary>Position in the clean text of the first delayed character.</summary>
        public int Position { get; }
        /// <summary>Length of the wait, in seconds.</summary>
        public float Duration { get; }

        internal TextPause(int position, float duration) {
            Position = position;
            Duration = duration;
        }
    }
}
