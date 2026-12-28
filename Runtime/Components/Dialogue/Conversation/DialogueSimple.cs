using UnityEngine;
using WealksPlayground.Components.Dialogue.Runtime.Conditional;
using WealksPlayground.Components.Dialogue.Runtime.Enums;
using WealksPlayground.Components.Dialogue.Runtime.POCOs;

namespace WealksPlayground.Components.Dialogue.Runtime.Conversation {
    public class DialogueSimple : DialogueBase {
        // Public properties
        public DialogueBase NextDialogue => GetNextDialogue();

        // Private variables
        private readonly ConditionalEntry<DialogueBase> nextDialogue;

        internal DialogueSimple(Actor actor, Mood mood, string section, string label, ConditionalEntry<DialogueBase> nextDialogue) : base(actor, mood, section, label, null) {
            this.nextDialogue = nextDialogue;
        }

        internal DialogueSimple(Actor actor, Mood mood, string freeText, ConditionalEntry<DialogueBase> nextDialogue) : base(actor, mood, null, null, freeText) {
            this.nextDialogue = nextDialogue;
        }

        #region Private methods
        private DialogueBase GetNextDialogue() {
            return nextDialogue?.Value;
        }
        #endregion
    }
}
