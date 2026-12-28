using System;

namespace WealksPlayground.Architecture.SignalHub.Runtime.Entities {
    /// <summary>
    /// Immutable identity of a signal, formed by its source type and event name. Two signals are
    /// equal when their Source and Event match; NotifyImmediate is a per-call option and does not
    /// take part in the identity.
    /// </summary>
    public readonly struct Signal : IEquatable<Signal> {
        /// <summary>Type that owns the event, used as the first half of the signal identity.</summary>
        public Type Source { get; }

        /// <summary>Event name, used as the second half of the signal identity.</summary>
        public string Event { get; }

        /// <summary>When true, requests replay/sticky notification on register or subscribe. Not part of the identity.</summary>
        public bool NotifyImmediate { get; }

        /// <summary>Initializes a new <see cref="Signal"/> with the given source, event name and immediate-notify option.</summary>
        /// <param name="source">Type that owns the event.</param>
        /// <param name="event">Event name that identifies the signal within its source.</param>
        /// <param name="notifyImmediate">Whether register/subscribe should replay the signal immediately.</param>
        public Signal(Type source, string @event, bool notifyImmediate) {
            Source = source;
            Event = @event;
            NotifyImmediate = notifyImmediate;
        }

        #region Public calls
        /// <summary>Returns true when both signals share the same Source and Event.</summary>
        public bool Equals(Signal other) {
            return Source == other.Source && Event == other.Event;
        }

        /// <summary>Returns true when the object is a <see cref="Signal"/> with the same identity.</summary>
        public override bool Equals(object obj) {
            return obj is Signal other && Equals(other);
        }

        /// <summary>Returns a hash combining Source and Event, consistent with equality.</summary>
        public override int GetHashCode() {
            return HashCode.Combine(Source, Event);
        }
        #endregion
    }
}
