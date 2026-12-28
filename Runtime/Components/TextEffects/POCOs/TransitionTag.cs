namespace WealksPlayground.Components.TextEffects.Runtime.POCOs {
    /// <summary>Transition requested by an <c>in</c> or <c>out</c> tag for the whole text.</summary>
    public sealed class TransitionTag {
        internal const string DURATION_PARAMETER = "dur";
        internal const string STAGGER_PARAMETER = "stagger";
        internal const string DELAY_PARAMETER = "delay";

        /// <summary>Preset of the transition, as it was registered.</summary>
        public string Preset { get; }
        /// <summary>Parameters written in the tag, including the timing ones.</summary>
        public TagParams Parameters { get; }

        internal TransitionTag(string preset, TagParams parameters) {
            Preset = preset;
            Parameters = parameters;
        }

        #region Public methods
        /// <summary>Returns the seconds each character takes, or <paramref name="defaultValue"/> when the tag does not set them.</summary>
        /// <param name="defaultValue">Value used when the parameter is missing.</param>
        public float GetDuration(float defaultValue) {
            return Parameters.Get(DURATION_PARAMETER, defaultValue);
        }

        /// <summary>Returns the seconds between two characters, or <paramref name="defaultValue"/> when the tag does not set them.</summary>
        /// <param name="defaultValue">Value used when the parameter is missing.</param>
        public float GetStagger(float defaultValue) {
            return Parameters.Get(STAGGER_PARAMETER, defaultValue);
        }

        /// <summary>
        /// Gets the seconds between the end of the appearance and the automatic exit, and returns whether the
        /// tag sets them. Without a delay the text only leaves on request.
        /// </summary>
        /// <param name="delay">Seconds written in the tag, or zero when they are missing.</param>
        public bool TryGetDelay(out float delay) {
            return Parameters.TryGet(DELAY_PARAMETER, out delay);
        }
        #endregion
    }
}
