namespace WealksPlayground.Components.TextEffects.Runtime.Timing {
    // The default value is an instantaneous transition
    internal readonly struct TransitionTiming {
        public float Duration { get; }
        public float Stagger { get; }

        public TransitionTiming(float duration, float stagger) {
            Duration = duration;
            Stagger = stagger;
        }
    }
}
