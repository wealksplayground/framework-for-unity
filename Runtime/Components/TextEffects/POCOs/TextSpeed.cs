namespace WealksPlayground.Components.TextEffects.Runtime.POCOs {
    /// <summary>Change of pace of the appearance from a position of the clean text onwards.</summary>
    public readonly struct TextSpeed {
        /// <summary>Position in the clean text of the first character with this pace.</summary>
        public int Position { get; }
        /// <summary>How many times faster than normal the characters follow each other.</summary>
        public float Multiplier { get; }

        internal TextSpeed(int position, float multiplier) {
            Position = position;
            Multiplier = multiplier;
        }
    }
}
