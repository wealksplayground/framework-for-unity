using System;
using System.Diagnostics.CodeAnalysis;

namespace WealksPlayground.Systems.StateMachine.Runtime.States {
    /// <summary>
    /// Represents a single node in a finite state machine.
    /// States are identified and compared by name using ordinal string equality.
    /// </summary>
    public class State : IEquatable<State> {
        /// <summary>Transition source that matches any active state.</summary>
        public static State Any { get; } = new State("Any");

        /// <summary>Implicit entry point of a state machine. Transitions from Entry determine the first real state.</summary>
        public static State Entry { get; } = new State("Entry");

        /// <summary>Signals the runner to exit the current state machine when reached.</summary>
        public static State Exit { get; } = new State("Exit");

        /// <summary>Gets the name that uniquely identifies this state within a state machine.</summary>
        public string Name => name;

        /// <summary>Gets the callback invoked when this state is entered. May be <see langword="null"/>.</summary>
        public Action OnEnter => onEnter;

        /// <summary>Per-frame callback invoked with the elapsed delta time. May be null.</summary>
        public Action<float> Update => update;

        /// <summary>Fixed-update callback invoked with the fixed delta time. May be null.</summary>
        public Action<float> FixedUpdate => fixedUpdate;

        /// <summary>Gets the callback invoked when this state is exited. May be <see langword="null"/>.</summary>
        public Action OnExit => onExit;

        // Private variables
        private readonly string name;
        private readonly Action onEnter;
        private readonly Action<float> update;
        private readonly Action<float> fixedUpdate;
        private readonly Action onExit;

        /// <summary>Reserved for singleton special states. No callbacks.</summary>
        /// <param name="name">Reserved name.</param>
        private State(string name) {
            this.name = name;
        }

        /// <summary>Initializes a new state with the given name and optional lifecycle callbacks.</summary>
        /// <param name="name">
        /// The name that uniquely identifies this state within a state machine.
        /// Two states with the same name are considered equal.
        /// </param>
        /// <param name="onEnter">Callback invoked when the state is entered.</param>
        /// <param name="update">Callback invoked every frame with the delta time while active.</param>
        /// <param name="fixedUpdate">Callback invoked on every physics step while active.</param>
        /// <param name="onExit">Callback invoked when the state is exited.</param>
        public State(string name, Action onEnter = null, Action<float> update = null, Action<float> fixedUpdate = null, Action onExit = null) {
            this.name = name;
            this.onEnter = onEnter;
            this.update = update;
            this.fixedUpdate = fixedUpdate;
            this.onExit = onExit;
        }

        #region Public calls
        /// <summary>Returns true if obj is a State with the same name.</summary>
        /// <param name="obj">The object to compare with.</param>
        public override bool Equals([NotNullWhen(true)] object obj) {
            return obj is State other && name.Equals(other.name, StringComparison.Ordinal);
        }

        /// <summary>Returns true if both states have the same name.</summary>
        /// <param name="other">The other state to compare with.</param>
        public bool Equals(State other) {
            return other is not null && name.Equals(other.name, StringComparison.Ordinal);
        }

        /// <summary>Returns true if both states have the same name.</summary>
        /// <param name="left">Left operand.</param>
        /// <param name="right">Right operand.</param>
        public static bool operator ==(State left, State right) {
            return Equals(left, right);
        }

        /// <summary>Returns true if the states have different names.</summary>
        /// <param name="left">Left operand.</param>
        /// <param name="right">Right operand.</param>
        public static bool operator !=(State left, State right) {
            return !Equals(left, right);
        }

        /// <summary>Returns a hash code derived from the state's name.</summary>
        public override int GetHashCode() {
            return name.GetHashCode();
        }
        #endregion
    }
}
