using WealksPlayground.Components.Dialogue.Runtime.Conditional;
using WealksPlayground.Components.Dialogue.Runtime.Enums;

namespace WealksPlayground.Components.Dialogue.Runtime.Conversation {
    /// <summary>
    /// Root of a dialogue whose first link is a branch. It keeps the branch unresolved until the dialogue
    /// starts, so its condition reads the game state of that moment and runs on the caller's thread instead of
    /// the background thread that loads the file.
    /// </summary>
    internal sealed class DialogueBranchRoot : DialogueBase {
        // Private variables
        private readonly ConditionalEntry<DialogueBase> entry;

        internal DialogueBranchRoot(ConditionalEntry<DialogueBase> entry) : base(null, Mood.None, null, null, null) {
            this.entry = entry;
        }

        #region Internal calls
        internal DialogueBase Resolve() {
            return entry.Value;
        }
        #endregion
    }
}
