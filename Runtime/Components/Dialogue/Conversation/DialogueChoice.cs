using System.Collections.Generic;
using WealksPlayground.Components.Dialogue.Runtime.Conditional;
using WealksPlayground.Components.Dialogue.Runtime.Enums;
using WealksPlayground.Components.Dialogue.Runtime.POCOs;

namespace WealksPlayground.Components.Dialogue.Runtime.Conversation {
    public class DialogueChoice : DialogueBase {
        // Public properties
        public Choice[] Choices => GetChoices();

        // Private variables
        private readonly ConditionalEntry<Choice>[] choices;

        internal DialogueChoice(Actor actor, Mood mood, string section, string label, ConditionalEntry<Choice>[] choices) : base(actor, mood, section, label, null) {
            this.choices = choices;
        }

        internal DialogueChoice(Actor actor, Mood mood, string freeText, ConditionalEntry<Choice>[] choices) : base(actor, mood, null, null, freeText) {
            this.choices = choices;
        }

        #region Private methods
        private Choice[] GetChoices() {
            var choices = new List<Choice>();
            if (this.choices != null)
                foreach (var conditional in this.choices)
                    choices.Add(conditional.Value);

            return choices.ToArray();
        }
        #endregion
    }
}
