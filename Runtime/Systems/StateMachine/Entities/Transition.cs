using System;
using WealksPlayground.Systems.StateMachine.Runtime.States;

namespace WealksPlayground.Systems.StateMachine.Runtime.Entities {
    /// <summary>
    /// Represents a directed edge in a <see cref="StateMachine"/> that links a source state to a target state
    /// and fires when its condition evaluates to <see langword="true"/>.
    /// </summary>
    internal sealed class Transition {
        /// <summary>Gets the state from which this transition originates. Use <see cref="State.Any"/> to match any active state.</summary>
        public State FromState => fromState;

        /// <summary>Gets the state that will become active when this transition fires.</summary>
        public State ToState => toState;

        /// <summary>Condition evaluated each frame; fires the transition when true.</summary>
        public Func<bool> Condition => condition;

        /// <summary>Evaluation order among transitions from the same source. Higher values run first.</summary>
        public int Priority => priority;

        /// <summary>Registration order used to keep equal-priority transitions in a deterministic, stable order.</summary>
        public int InsertionIndex => insertionIndex;

        // Private variables
        private readonly State fromState;
        private readonly State toState;
        private readonly Func<bool> condition;
        private readonly int priority;
        private readonly int insertionIndex;

        /// <summary>Initializes a new transition.</summary>
        /// <param name="fromState">Source state. Use State.Any for a global transition.</param>
        /// <param name="toState">Target state when the transition fires.</param>
        /// <param name="condition">Evaluated each frame; fires the transition when true.</param>
        /// <param name="priority">Evaluation order. Higher values run first. Default 0.</param>
        /// <param name="insertionIndex">Registration order used to break priority ties deterministically.</param>
        internal Transition(State fromState, State toState, Func<bool> condition, int priority, int insertionIndex) {
            this.fromState = fromState;
            this.toState = toState;
            this.condition = condition;
            this.priority = priority;
            this.insertionIndex = insertionIndex;
        }
    }
}
