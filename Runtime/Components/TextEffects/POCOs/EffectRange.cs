namespace WealksPlayground.Components.TextEffects.Runtime.POCOs {
    /// <summary>Stretch of the clean text affected by an effect tag.</summary>
    public readonly struct EffectRange {
        /// <summary>Tag of the effect, as it was registered.</summary>
        public string Tag { get; }
        /// <summary>Position in the clean text of the first affected character.</summary>
        public int Start { get; }
        /// <summary>Position in the clean text after the last affected character.</summary>
        public int End { get; }
        /// <summary>Parameters written in the tag.</summary>
        public TagParams Parameters { get; }

        internal EffectRange(string tag, int start, int end, TagParams parameters) {
            Tag = tag;
            Start = start;
            End = end;
            Parameters = parameters;
        }

        #region Public methods
        /// <summary>Returns whether a position of the clean text is inside the range.</summary>
        /// <param name="position">Position in the clean text.</param>
        public bool Contains(int position) {
            return position >= Start && position < End;
        }
        #endregion

        internal EffectRange WithEnd(int end) {
            return new EffectRange(Tag, Start, end, Parameters);
        }
    }
}
