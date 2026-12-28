using System.Collections.Generic;
using WealksPlayground.Components.Dialogue.Runtime.Conditional;
using WealksPlayground.Components.Dialogue.Runtime.Enums;
using WealksPlayground.Components.Dialogue.Runtime.POCOs;

namespace WealksPlayground.Components.Dialogue.Runtime.Conversation {
    public abstract class DialogueBase {
        // Public properties
        public Actor Actor => actor;
        public Mood Mood => mood;
        public string Section => section;
        public string Label => label;
        public string FreeText => freeText;

        // Private variables
        private readonly Actor actor;
        private readonly Mood mood;
        private readonly string section;
        private readonly string label;
        private readonly string freeText;
        private ConditionalEntry<Event>[] onEnter;
        private ConditionalEntry<Event>[] onExit;

        internal DialogueBase(Actor actor, Mood mood, string section, string label, string freeText) {
            this.actor = actor;
            this.mood = mood;
            this.section = section;
            this.label = label;
            this.freeText = freeText;
            onEnter = null;
            onExit = null;
        }

        #region Internal calls
        internal void SetOnEnterEvents(ConditionalEntry<Event>[] events) {
            onEnter = events;
        }

        internal void SetOnExitEvents(ConditionalEntry<Event>[] events) {
            onExit = events;
        }

        internal void OnEnter() {
            var events = GetEvents(onEnter);
            foreach (var e in events)
                e.Action?.Invoke();
        }

        internal void OnExit() {
            var events = GetEvents(onExit);
            foreach (var e in events)
                e.Action?.Invoke();
        }
        #endregion

        #region Auxiliar functions
        private static Event[] GetEvents(ConditionalEntry<Event>[] events) {
            var eventList = new List<Event>();
            if (events != null)
                foreach (var conditional in events)
                    eventList.Add(conditional.Value);

            return eventList.ToArray();
        }
        #endregion
    }
}
