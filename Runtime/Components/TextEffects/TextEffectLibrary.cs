using System;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Definitions;
using WealksPlayground.Components.TextEffects.Runtime.Parsing;

namespace WealksPlayground.Components.TextEffects.Runtime {
    /// <summary>Asset with the effects and transitions that the texts can use.</summary>
    [CreateAssetMenu(menuName = "Wealk's Playground/Text Effects/Library", fileName = "TextEffectLibrary")]
    public sealed class TextEffectLibrary : ScriptableObject {
        /// <summary>Tags and presets of the definitions in the library.</summary>
        public TextEffectTagSet TagSet {
            get {
                if (tagSet == null) IndexDefinitions();
                return tagSet;
            }
        }

        // Editor variables
        [SerializeField]
        private List<TextEffectDefinition> definitions = new List<TextEffectDefinition>();

        // Private variables
        private readonly Dictionary<string, TextEffectDefinition> effects = new Dictionary<string, TextEffectDefinition>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, TextTransitionDefinition> transitions = new Dictionary<string, TextTransitionDefinition>(StringComparer.OrdinalIgnoreCase);
        private TextEffectTagSet tagSet;

        #region Unity methods
        private void OnValidate() {
            tagSet = null;
        }
        #endregion

        #region Public methods
        /// <summary>Gets the definition of an effect and returns whether the library has it.</summary>
        /// <param name="tag">Name of the tag, case-insensitive.</param>
        /// <param name="definition">Definition of the effect, or <c>null</c> when there is none.</param>
        public bool TryGetEffect(string tag, out TextEffectDefinition definition) {
            if (tagSet == null) IndexDefinitions();

            return effects.TryGetValue(tag, out definition);
        }

        /// <summary>Gets the definition of a transition and returns whether the library has it.</summary>
        /// <param name="preset">Name of the preset, case-insensitive.</param>
        /// <param name="definition">Definition of the transition, or <c>null</c> when there is none.</param>
        public bool TryGetTransition(string preset, out TextTransitionDefinition definition) {
            if (tagSet == null) IndexDefinitions();

            return transitions.TryGetValue(preset, out definition);
        }
        #endregion

        #region Private methods
        private void IndexDefinitions() {
            tagSet = new TextEffectTagSet();
            effects.Clear();
            transitions.Clear();

            foreach (var definition in definitions)
                if (definition != null && !TryIndex(definition)) Debug.LogError($"The tag '{definition.Tag}' of '{definition.name}' is not valid, is repeated or belongs to TextMeshPro; it is ignored.", this);
        }

        private bool TryIndex(TextEffectDefinition definition) {
            if (definition is TextTransitionDefinition transition) {
                return tagSet.TryAddTransition(transition.Tag, transition.ParameterNames) && transitions.TryAdd(transition.Tag, transition);
            }

            return tagSet.TryAddEffect(definition.Tag, definition.ParameterNames) && effects.TryAdd(definition.Tag, definition);
        }
        #endregion
    }
}
