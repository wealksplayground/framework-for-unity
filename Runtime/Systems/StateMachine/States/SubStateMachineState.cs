using System;

namespace WealksPlayground.Systems.StateMachine.Runtime.States {
    /// <summary>
    /// A <see cref="State"/> that, when entered, activates a nested <see cref="StateMachine"/>.
    /// Update and FixedUpdate are always null; the nested machine's active state handles them.
    /// </summary>
    public sealed class SubStateMachineState : State {
        /// <summary>Gets the nested <see cref="StateMachine"/> that will be executed when this state is active.</summary>
        public StateMachine StateMachine => stateMachine;

        // Private variables
        private readonly StateMachine stateMachine;

        /// <summary>Initializes a new sub-state machine state. Its name is taken from the nested machine.</summary>
        /// <param name="stateMachine">The nested machine to execute. Must not be null.</param>
        /// <param name="onEnter">Invoked before the nested machine is activated. Optional.</param>
        /// <param name="onExit">Invoked after the nested machine exits. Optional.</param>
        public SubStateMachineState(StateMachine stateMachine, Action onEnter = null, Action onExit = null) : base(stateMachine.Name, onEnter, null, null, onExit) {
            this.stateMachine = stateMachine;
        }
    }
}
