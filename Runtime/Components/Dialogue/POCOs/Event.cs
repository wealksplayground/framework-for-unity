using System;

namespace WealksPlayground.Components.Dialogue.Runtime.POCOs {
    public class Event {
        public string Name { get; set; }
        public Action Action { get; set; }
    }
}
