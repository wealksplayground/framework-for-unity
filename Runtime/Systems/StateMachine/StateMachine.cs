using System;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.StateMachine.Runtime.Entities;
using WealksPlayground.Systems.StateMachine.Runtime.States;

namespace WealksPlayground.Systems.StateMachine.Runtime {
    /// <summary>
    /// Defines the topology of a finite state machine: states and transitions.
    /// <see cref="State.Entry"/>, <see cref="State.Exit"/>, and <see cref="State.Any"/> are pre-registered.
    /// Transitions are sorted by descending priority and evaluated every frame by <see cref="StateMachineRunner"/>.
    /// </summary>
    public sealed class StateMachine {
        /// <summary>Gets the name that identifies this state machine, used for debugging and events.</summary>
        public string Name => name;

        // Private variables
        private readonly string name;
        private readonly HashSet<State> states;
        private readonly List<Transition> anyTransitions;
        private readonly Dictionary<State, List<Transition>> stateTransitions;
        private int transitionCount;

        /// <summary>
        /// Initializes a new state machine with the given name.
        /// <see cref="State.Entry"/>, <see cref="State.Exit"/>, and <see cref="State.Any"/> are registered automatically.
        /// </summary>
        /// <param name="name">Human-readable identifier used for debugging and events.</param>
        public StateMachine(string name) {
            this.name = name;
            states = new HashSet<State> { State.Entry, State.Exit, State.Any };
            anyTransitions = new List<Transition>();
            stateTransitions = new Dictionary<State, List<Transition>>();
        }

        #region Public calls
        /// <summary>Registers a state in this machine so it can be referenced by transitions.</summary>
        /// <param name="state">The state to register. Must not be null or already exist in the machine.</param>
        public bool TryAddState(State state) {
            if (state == null) {
                Debug.LogError("State cannot be null.");
                return false;
            }

            if (state == State.Any || state == State.Entry || state == State.Exit) {
                Debug.LogError($"State name '{state.Name}' is reserved and cannot be registered.");
                return false;
            }

            if (states.Contains(state)) {
                Debug.LogError($"State '{state.Name}' already exists in the state machine.");
                return false;
            }

            states.Add(state);
            return true;
        }

        /// <summary>
        /// Adds a transition between two registered states. Both must be registered; to cannot be State.Any.
        /// State.Any as from creates a global transition evaluated regardless of the active state.
        /// </summary>
        /// <param name="from">Source state. Use State.Any for a global transition.</param>
        /// <param name="to">Target state. Cannot be State.Any.</param>
        /// <param name="condition">Fires the transition when true.</param>
        /// <param name="priority">Evaluation order among transitions from the same source. Default 0.</param>
        public bool TryAddTransition(State from, State to, Func<bool> condition, int priority = 0) {
            if (from == null) {
                Debug.LogError("From state cannot be null.");
                return false;
            }

            if (!states.Contains(from)) {
                Debug.LogError($"From state '{from.Name}' does not exist in the state machine.");
                return false;
            }

            if (to == null) {
                Debug.LogError("To state cannot be null.");
                return false;
            }

            if (to == State.Any) {
                Debug.LogError("To state cannot be 'Any'.");
                return false;
            }

            if (!states.Contains(to)) {
                Debug.LogError($"To state '{to.Name}' does not exist in the state machine.");
                return false;
            }

            if (condition == null) {
                Debug.LogError("Condition cannot be null.");
                return false;
            }

            var transition = new Transition(from, to, condition, priority, transitionCount++);
            if (from == State.Any) {
                anyTransitions.Add(transition);
                anyTransitions.Sort(CompareTransitions);
            } else {
                if (!stateTransitions.TryGetValue(from, out var stateTransitionList)) {
                    stateTransitions[from] = new List<Transition> { transition };
                } else {
                    stateTransitionList.Add(transition);
                    stateTransitionList.Sort(CompareTransitions);
                }
            }

            return true;
        }
        #endregion

        #region Internal methods
        /// <summary>Returns the first transition target whose condition is true. Evaluates Any transitions first, then state-specific.</summary>
        /// <param name="state">The currently active state.</param>
        /// <param name="toState">The target state if a transition fired; otherwise null.</param>
        /// <param name="canReenter">Whether an Any transition may target <paramref name="state"/> itself, as when its nested machine has finished.</param>
        internal bool TryEvaluateTransitions(State state, out State toState, bool canReenter = false) {
            if (TryEvaluateAnyTransitions(state, out toState, canReenter))
                return true;
            if (stateTransitions.TryGetValue(state, out var stateTransitionList) && TryEvaluateTransitions(stateTransitionList, out toState))
                return true;

            toState = null;
            return false;
        }

        /// <summary>
        /// Returns the first Any transition target whose condition is true. When that target is already the active
        /// state it is kept: nothing fires, and lower-priority Any transitions do not preempt it.
        /// </summary>
        /// <param name="state">The currently active state.</param>
        /// <param name="toState">The target state if a transition fired; otherwise null.</param>
        /// <param name="canReenter">Whether the transition may target <paramref name="state"/> itself.</param>
        internal bool TryEvaluateAnyTransitions(State state, out State toState, bool canReenter = false) {
            if (TryEvaluateTransitions(anyTransitions, out toState) && (canReenter || toState != state))
                return true;

            toState = null;
            return false;
        }
        #endregion

        #region Auxiliar functions
        /// <summary>Returns the target of the first truthy transition in the list, or null if none fired.</summary>
        /// <param name="transitions">Pre-sorted transition list.</param>
        /// <param name="toState">Target state of the fired transition, or null.</param>
        private bool TryEvaluateTransitions(List<Transition> transitions, out State toState) {
            toState = null;
            foreach (var transition in transitions)
                if (transition.Condition()) {
                    toState = transition.ToState;
                    break;
                }

            return toState != null;
        }

        /// <summary>
        /// Orders transitions by descending priority, breaking ties by ascending insertion index so that
        /// equal-priority transitions are evaluated in their deterministic registration order.
        /// </summary>
        /// <param name="left">Left operand.</param>
        /// <param name="right">Right operand.</param>
        private static int CompareTransitions(Transition left, Transition right) {
            var priorityComparison = right.Priority.CompareTo(left.Priority);
            return priorityComparison != 0 ? priorityComparison : left.InsertionIndex.CompareTo(right.InsertionIndex);
        }
        #endregion
    }
}
