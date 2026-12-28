using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Definitions {
    /// <summary>
    /// Asset that describes an effect: its tag, its default values and how to create it. A new effect only needs
    /// a class that derives from this one and an asset of it in the <see cref="TextEffectLibrary"/>.
    /// </summary>
    public abstract class TextEffectDefinition : ScriptableObject {
        /// <summary>Name of the tag, without brackets.</summary>
        public abstract string Tag { get; }
        /// <summary>Names of the parameters that the tag accepts.</summary>
        public abstract string[] ParameterNames { get; }
        /// <summary>
        /// Whether it moves or resizes the characters. <see cref="TextEffectSettings.ReducedMotion"/> stops the
        /// effects that do and replaces the transitions with a fade.
        /// </summary>
        public virtual bool IsMotion => false;

        // Tells the texts on screen that a value has been edited. It never changes in a build
        internal static int Revision { get; private set; }

        #region Unity methods
        /// <summary>Updates the texts on screen when a value is edited. Overrides must call the base method.</summary>
        protected virtual void OnValidate() {
            Revision++;
        }
        #endregion

        #region Public methods
        /// <summary>Creates the effect of one tag. It is called when the text, the library or the reduced motion change, not in every frame.</summary>
        /// <param name="parameters">Values written in the tag.</param>
        public abstract ICharEffect Create(TagParams parameters);
        #endregion
    }
}
