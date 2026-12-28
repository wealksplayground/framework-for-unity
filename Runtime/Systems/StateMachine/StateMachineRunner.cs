using System;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.StateMachine.Runtime.POCOs;
using WealksPlayground.Systems.StateMachine.Runtime.States;

namespace WealksPlayground.Systems.StateMachine.Runtime {
    /// <summary>
    /// Executes a <see cref="StateMachine"/> and manages nested sub-machines via an internal stack.
    /// State lifecycle: <c>OnEnter → Update/FixedUpdate → OnExit</c>.
    /// While running, the stack holds at least the root sentinel (whose <see cref="StateMachineRunnerContext.ParentMachine"/> is <see langword="null"/>).
    /// </summary>
    public class StateMachineRunner {
        /// <summary>Raised when the active StateMachine changes. Args: previous machine, new machine.</summary>
        public event Action<StateMachine, StateMachine> OnStateMachineChanged;

        /// <summary>Raised when the active State changes. Args: previous state (may be null), new state.</summary>
        public event Action<State, State> OnStateChanged;

        /// <summary>Gets the currently executing <see cref="StateMachine"/>, or <see langword="null"/> if uninitialized.</summary>
        public StateMachine CurrentStateMachine => isInitialized ? stateMachine : null;

        /// <summary>Gets the currently executing <see cref="State"/>, or <see langword="null"/> if uninitialized.</summary>
        public State CurrentState => isInitialized ? state : null;

        /// <summary>Gets whether the runner has been started and is actively executing a state machine.</summary>
        public bool IsInitialized => isInitialized;

        // Private variables
        private readonly List<StateMachineRunnerContext> stateMachineStack;
        private StateMachine stateMachine;
        private State state;
        private bool isInitialized;

        /// <summary>Initializes a new unstarted runner.</summary>
        public StateMachineRunner() {
            stateMachineStack = new List<StateMachineRunnerContext>();
            stateMachine = null;
            state = null;
            isInitialized = false;
        }

        #region Public calls
        /// <summary>
        /// Resets the runner back to the root state machine and re-evaluates its entry transition.
        /// No <c>OnExit</c> callbacks are invoked during the unwind.
        /// </summary>
        public void ResetStateMachine() {
            if (!isInitialized) {
                Debug.LogError("State machine is not running. Call Start before resetting.");
                return;
            }

            while (stateMachineStack.Count > 1)
                stateMachine = PopContext().ParentMachine;

            var rootMachine = stateMachine;
            stateMachineStack.Clear();
            stateMachine = null;

            EnterStateMachine(rootMachine, null);
        }

        /// <summary>Starts the runner with the given state machine. Logs an error if already running.</summary>
        /// <param name="initialStateMachine">The root state machine to execute. Must not be null.</param>
        public void Start(StateMachine initialStateMachine) {
            if (initialStateMachine == null) {
                Debug.LogError($"State machine is null.");
                return;
            }

            if (isInitialized) {
                Debug.LogError($"State machine '{stateMachine.Name}' is already running. It must exit before starting another one; to restart it, call ResetStateMachine.");
                return;
            }

            isInitialized = true;
            EnterStateMachine(initialStateMachine, null);
        }

        /// <summary>Advances the state machine by one frame: invokes the active state's update callback and evaluates transitions.</summary>
        /// <param name="deltaTime">Elapsed time in seconds since the last frame.</param>
        public void Update(float deltaTime) {
            if (isInitialized) {
                state.Update?.Invoke(deltaTime);

                if (TryInterruptFromParent()) return;

                if (stateMachine.TryEvaluateTransitions(state, out var newState)) {
                    if (newState == State.Exit) ExitStateMachine();
                    else {
                        ChangeState(newState);
                        if (newState is SubStateMachineState substate)
                            EnterStateMachine(substate.StateMachine, substate);
                    }
                }
            }
        }

        /// <summary>Invokes the active state's fixed-update callback. Does nothing if not initialized.</summary>
        /// <param name="fixedDeltaTime">Fixed physics time step in seconds.</param>
        public void FixedUpdate(float fixedDeltaTime) {
            if (isInitialized)
                state.FixedUpdate?.Invoke(fixedDeltaTime);
        }
        #endregion

        #region Private methods
        /// <summary>Pushes the current context and activates a new state machine from its Entry transition.</summary>
        /// <param name="newStateMachine">The state machine to activate.</param>
        /// <param name="substate">Sub-state that triggered this entry, stored for exit handling. Null for root.</param>
        private void EnterStateMachine(StateMachine newStateMachine, SubStateMachineState substate) {
            stateMachineStack.Add(new StateMachineRunnerContext(stateMachine, substate));

            var oldStateMachine = stateMachine;
            stateMachine = newStateMachine;
            if (oldStateMachine != null) OnStateMachineChanged?.Invoke(oldStateMachine, stateMachine);

            var oldState = state;
            state = State.Entry;
            OnStateChanged?.Invoke(oldState, state);

            if (stateMachine.TryEvaluateTransitions(State.Entry, out var newState)) {
                if (newState == State.Exit) {
                    ExitStateMachine();
                    return;
                }

                ChangeState(newState);
                if (newState is SubStateMachineState entrySubstate)
                    EnterStateMachine(entrySubstate.StateMachine, entrySubstate);
            }
        }

        /// <summary>
        /// Exits the current machine and resumes the parent if a transition exists from the sub-state.
        /// Compound exit: lastSubState.OnExit → subState.OnExit → newParentState.OnEnter.
        /// Resets the runner (IsInitialized = false, state and stack cleared) when reaching the root sentinel.
        /// </summary>
        private void ExitStateMachine() {
            while (stateMachineStack.Count > 1) {
                var context = PopContext();
                var oldStateMachine = stateMachine;
                stateMachine = context.ParentMachine;

                OnStateMachineChanged?.Invoke(oldStateMachine, stateMachine);

                if (context.SubStateMachineState != null && stateMachine.TryEvaluateTransitions(context.SubStateMachineState, out var newParentState, true)) {
                    var oldState = state;
                    state?.OnExit?.Invoke();
                    context.SubStateMachineState.OnExit?.Invoke();

                    EnterParentState(oldState, newParentState);
                    return;
                }

                state?.OnExit?.Invoke();
                context.SubStateMachineState?.OnExit?.Invoke();
                state = null;
            }

            ChangeState(State.Exit);
            stateMachineStack.Clear();
            stateMachine = null;
            state = null;
            isInitialized = false;
        }

        /// <summary>
        /// Evaluates the Any transitions of every parent machine, outermost first, so a global interrupt also
        /// preempts nested machines. Unwinds down to the machine whose transition fired.
        /// </summary>
        private bool TryInterruptFromParent() {
            for (var i = 1; i < stateMachineStack.Count; i++) {
                var context = stateMachineStack[i];
                if (context.ParentMachine.TryEvaluateAnyTransitions(context.SubStateMachineState, out var newState)) {
                    var oldState = state;
                    UnwindTo(i);
                    EnterParentState(oldState, newState);
                    return true;
                }
            }

            return false;
        }

        /// <summary>Exits the active state and every nested machine until the stack holds <paramref name="depth"/> contexts.</summary>
        /// <param name="depth">Number of contexts to keep.</param>
        private void UnwindTo(int depth) {
            while (stateMachineStack.Count > depth) {
                var context = PopContext();
                var oldStateMachine = stateMachine;
                stateMachine = context.ParentMachine;

                OnStateMachineChanged?.Invoke(oldStateMachine, stateMachine);

                state?.OnExit?.Invoke();
                context.SubStateMachineState.OnExit?.Invoke();
                state = null;
            }
        }

        /// <summary>Activates a parent machine state once the nested machine has been exited.</summary>
        /// <param name="oldState">Last active state of the nested machine, reported in the change event.</param>
        /// <param name="newState">Parent state to enter; <see cref="State.Exit"/> keeps unwinding.</param>
        private void EnterParentState(State oldState, State newState) {
            if (newState == State.Exit) {
                state = null;
                ExitStateMachine();
                return;
            }

            state = newState;
            state.OnEnter?.Invoke();
            OnStateChanged?.Invoke(oldState, state);
            if (newState is SubStateMachineState substate)
                EnterStateMachine(substate.StateMachine, substate);
        }

        /// <summary>Removes and returns the innermost context.</summary>
        private StateMachineRunnerContext PopContext() {
            var lastIndex = stateMachineStack.Count - 1;
            var context = stateMachineStack[lastIndex];
            stateMachineStack.RemoveAt(lastIndex);
            return context;
        }

        /// <summary>Transitions into <paramref name="newState"/>, invoking <c>OnExit</c> on the current state and <c>OnEnter</c> on the new one.</summary>
        /// <param name="newState">The state to transition into.</param>
        private void ChangeState(State newState) {
            var oldState = state;
            state?.OnExit?.Invoke();
            state = newState;
            state.OnEnter?.Invoke();

            OnStateChanged?.Invoke(oldState, state);
        }
        #endregion
    }
}
