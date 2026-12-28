using WealksPlayground.Systems.StateMachine.Runtime.States;

namespace WealksPlayground.Systems.StateMachine.Runtime.POCOs {
    /// <summary>A stack frame used internally by <see cref="StateMachineRunner"/> to track the nested state machine hierarchy.</summary>
    internal sealed class StateMachineRunnerContext {
        /// <summary>Parent machine to return to after the current machine exits. Null for the root sentinel.</summary>
        public StateMachine ParentMachine => parentMachine;

        /// <summary>Sub-state in the parent that triggered the descent. Null for the root sentinel.</summary>
        public SubStateMachineState SubStateMachineState => subStateMachineState;

        // Private variables
        private readonly StateMachine parentMachine;
        private readonly SubStateMachineState subStateMachineState;

        /// <summary>Initializes a new runner context frame.</summary>
        /// <param name="parentMachine">Parent machine, or null for the root sentinel.</param>
        /// <param name="subStateMachineState">Triggering sub-state, or null for the root sentinel.</param>
        internal StateMachineRunnerContext(StateMachine parentMachine, SubStateMachineState subStateMachineState) {
            this.parentMachine = parentMachine;
            this.subStateMachineState = subStateMachineState;
        }
    }
}
