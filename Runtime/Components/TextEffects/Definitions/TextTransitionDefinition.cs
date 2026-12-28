using UnityEngine;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>
    /// Definition of a preset for the <c>in</c> and <c>out</c> tags. Its effect receives in the context a
    /// progress that goes from 0 to 1 when entering and from 1 to 0 when leaving, and must not change the
    /// character when it is 1. The character is always hidden when it is 0.
    /// </summary>
    public abstract class TextTransitionDefinition : TextEffectDefinition {
        /// <summary>Seconds that each character takes when the tag does not set them.</summary>
        public float Duration => duration;
        /// <summary>Seconds between two consecutive characters when the tag does not set them.</summary>
        public float Stagger => stagger;

        // Editor variables
        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds that each character takes.")]
        private float duration;
        [SerializeField]
        [Min(0f)]
        [Tooltip("Seconds between two consecutive characters.")]
        private float stagger;

        /// <summary>Initializes a new instance of the <see cref="TextTransitionDefinition"/> class.</summary>
        protected TextTransitionDefinition() : this(0.3f, 0.04f) { }

        /// <summary>Initializes a new instance with other values for the assets that are created from now on.</summary>
        /// <param name="defaultDuration">Seconds that each character takes.</param>
        /// <param name="defaultStagger">Seconds between two consecutive characters.</param>
        protected TextTransitionDefinition(float defaultDuration, float defaultStagger) {
            duration = defaultDuration;
            stagger = defaultStagger;
        }
    }
}
