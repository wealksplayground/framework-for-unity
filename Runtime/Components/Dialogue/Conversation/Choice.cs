using System.Collections.Generic;
using WealksPlayground.Components.Dialogue.Runtime.Conditional;
using WealksPlayground.Components.Dialogue.Runtime.POCOs;

namespace WealksPlayground.Components.Dialogue.Runtime.Conversation {
    public class Choice {
        // Public properties
        public string Section => section;
        public string Label => label;
        public string FreeText => freeText;
        public DialogueBase NextDialogue => GetNextDialogue();

        // Private variables
        private readonly string section;
        private readonly string label;
        private readonly string freeText;
        private readonly ConditionalEntry<DialogueBase> nextDialogue;
        private ConditionalEntry<Event>[] onSelect;

        internal Choice(string section, string label, ConditionalEntry<DialogueBase> nextDialogue) {
            this.section = section;
            this.label = label;
            this.nextDialogue = nextDialogue;
            onSelect = null;
        }

        internal Choice(string freeText, ConditionalEntry<DialogueBase> nextDialogue) {
            this.freeText = freeText;
            this.nextDialogue = nextDialogue;
            onSelect = null;
        }

        #region Internal calls
        internal void SetOnSelectEvents(ConditionalEntry<Event>[] events) {
            onSelect = events;
        }

        internal void OnSelect() {
            var events = GetOnSelect();
            foreach (var e in events)
                e.Action?.Invoke();
        }
        #endregion

        #region Private methods
        private DialogueBase GetNextDialogue() {
            return nextDialogue?.Value;
        }

        private Event[] GetOnSelect() {
            var events = new List<Event>();
            if (onSelect != null)
                foreach (var conditional in onSelect)
                    events.Add(conditional.Value);

            return events.ToArray();
        }
        #endregion
    }
}
