using System.Threading.Tasks;
using UnityEngine;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime {
    /// <summary>
    /// MonoBehaviour that owns a <see cref="DialogueRegistry"/> and loads dialogues through the
    /// <see cref="DialogueStore"/>. Game code binds the dialogue's events and functions either by overriding
    /// <see cref="RegisterBindings"/> or through the exposed <see cref="Registry"/>. The on-disk file format
    /// is selected in the Inspector.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Components/Dialogue")]
    public class DialogueComponent : MonoBehaviour {
        // Public properties
        /// <summary>Registry that binds the dialogue's events and functions to this game's callbacks.</summary>
        public DialogueRegistry Registry => registry;

        // Editor variables
        [SerializeField]
        private FileHandlingType fileHandlingType;

        // Private variables
        private DialogueRegistry registry;

        #region Unity methods
        private void Awake() {
            registry = new DialogueRegistry();
            RegisterBindings();
        }
        #endregion

        #region Public calls
        /// <summary>
        /// Loads the dialogue named <paramref name="dialogueName"/> from the fixed <c>StreamingAssets/Dialogues</c>
        /// root using this component's registry and file format. Returns the root <see cref="DialogueBase"/>,
        /// or <c>null</c> on failure.
        /// </summary>
        /// <param name="dialogueName">Dialogue file name without extension, located under the Dialogues root.</param>
        public Task<DialogueBase> LoadDialogueAsync(string dialogueName) {
            return DialogueStore.LoadDialogue(dialogueName, registry, fileHandlingType);
        }
        #endregion

        #region Overridable methods
        /// <summary>
        /// Binds the game's event and function callbacks on <see cref="Registry"/>. Called once in
        /// <c>Awake</c>; override it to register by code, e.g.
        /// <c>Registry.RegisterFunction&lt;bool&gt;("HasKey", arguments =&gt; inventory.HasKey())</c>.
        /// </summary>
        protected virtual void RegisterBindings() {
        }
        #endregion
    }
}
