using System;
using System.Threading.Tasks;
using WealksPlayground.Components.Dialogue.Runtime.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Conversation {
    /// <summary>
    /// Flow node that jumps into another dialogue and ends the current one without returning. It carries no
    /// line of its own; its target file is loaded on demand when the traversal reaches it, so a dialogue only
    /// pulls in its subdialogues as they are entered.
    /// </summary>
    public sealed class DialogueSubdialogue : DialogueBase {
        // Private variables
        private readonly Func<Task<DialogueBase>> rootLoader;

        internal DialogueSubdialogue(Func<Task<DialogueBase>> rootLoader) : base(null, Mood.None, null, null, null) {
            this.rootLoader = rootLoader;
        }

        #region Internal calls
        // Deferred load: the sibling file is read only once the traversal enters this node.
        internal Task<DialogueBase> LoadRootAsync() {
            return rootLoader();
        }
        #endregion
    }
}
