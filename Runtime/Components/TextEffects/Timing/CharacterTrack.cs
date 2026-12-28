namespace WealksPlayground.Components.TextEffects.Runtime.Timing {
    internal struct CharacterTrack {
        // Number of staggers before the character appears. The changes of pace make it different from its index
        public float Beat { get; set; }
        public float PauseOffset { get; set; }
        // Progress of each transition when the current state started
        public float InitialAppearance { get; set; }
        public float InitialDisappearance { get; set; }

        public readonly bool IsHidden => InitialAppearance <= 0f || InitialDisappearance <= 0f;

        public void SetInitialProgress(float appearance, float disappearance) {
            InitialAppearance = appearance;
            InitialDisappearance = disappearance;
        }
    }
}
