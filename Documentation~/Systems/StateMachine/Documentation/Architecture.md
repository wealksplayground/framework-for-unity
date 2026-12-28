# Architecture

## Overview

The StateMachine system is split into two distinct responsibilities:

| Class | Responsibility |
|---|---|
| `StateMachine` | **Topology** — owns the set of states and transitions. Stateless at runtime. |
| `StateMachineRunner` | **Execution** — drives the active state through its lifecycle and manages the sub-machine stack. |

This separation means that several runners can execute the same `StateMachine` object at once, because it stores nothing about the execution. They share its callbacks and conditions, so characters whose callbacks use their own data need a `StateMachine` each.

---

## Class Diagram

```mermaid
classDiagram
    class State {
        +string Name
        +Action OnEnter
        +Action~float~ Update
        +Action~float~ FixedUpdate
        +Action OnExit
        +static State Any
        +static State Entry
        +static State Exit
    }

    class SubStateMachineState {
        +StateMachine StateMachine
    }

    class Transition {
        <<internal>>
        +State FromState
        +State ToState
        +Func~bool~ Condition
        +int Priority
        +int InsertionIndex
    }

    class StateMachine {
        +string Name
        +TryAddState(State) bool
        +TryAddTransition(State, State, Func~bool~, int) bool
        ~TryEvaluateTransitions(State, out State, bool) bool
        ~TryEvaluateAnyTransitions(State, out State, bool) bool
    }

    class StateMachineRunnerContext {
        <<internal>>
        +StateMachine ParentMachine
        +SubStateMachineState SubStateMachineState
    }

    class StateMachineRunner {
        +event OnStateMachineChanged
        +event OnStateChanged
        +StateMachine CurrentStateMachine
        +State CurrentState
        +bool IsInitialized
        +Start(StateMachine)
        +Update(float)
        +FixedUpdate(float)
        +ResetStateMachine()
    }

    State <|-- SubStateMachineState
    StateMachine "1" o-- "*" State
    StateMachine "1" o-- "*" Transition
    Transition --> State : FromState / ToState
    SubStateMachineState --> StateMachine : nested
    StateMachineRunner --> StateMachine : executes
    StateMachineRunner --> State : active state
    StateMachineRunner "1" o-- "*" StateMachineRunnerContext : stack
    StateMachineRunnerContext --> StateMachine : parent
    StateMachineRunnerContext --> SubStateMachineState : entry point
```

---

## Stack and Root Sentinel

`StateMachineRunner` maintains a stack of `StateMachineRunnerContext`, stored in a `List` so that it can also be read from the outermost machine. While the runner is running, the stack contains at least one element: the **root sentinel**, which is pushed when `Start` is called. The root sentinel has `ParentMachine = null` and `SubStateMachineState = null`.

When the runner enters a `SubStateMachineState`, a new context frame is pushed:

```
Stack (top → bottom)
┌─────────────────────────────────────────┐
│ ParentMachine:      playerFsm (root)    │  ← pushed on sub-entry
│ SubStateMachineState: combatState       │
├─────────────────────────────────────────┤
│ ParentMachine:      null (sentinel)     │  ← always present
│ SubStateMachineState: null              │
└─────────────────────────────────────────┘
```

On exit, the runner pops contexts until it either finds a parent with a valid outgoing transition from the stored `SubStateMachineState`, or exhausts the stack (reaching the sentinel), at which point the root machine terminates and the runner **resets** (see [Termination and Restart](#termination-and-restart)).

---

## Termination and Restart

When the unwind reaches the root sentinel, the runner does not just stop — it fully resets itself:

- the active `StateMachine` and `State` are cleared to `null`,
- the stack is emptied,
- `isInitialized` is set back to `false`.

As a result, `CurrentStateMachine`, `CurrentState`, and `IsInitialized` report `null`/`false` once the root machine has exited, and `Start` can be called again to run the same (or a different) machine from `State.Entry`. The runner is therefore reusable across runs without allocating a new instance.

A transition that **targets `State.Exit`** triggers this unwind from every origin, including:

- the `Entry` transition evaluated inside `EnterStateMachine` (an `Entry → Exit` transition exits the machine immediately instead of parking the runner in `State.Exit`), and
- the parent transition evaluated while a nested machine is unwinding (a parent `SubStateMachineState → Exit` transition propagates the exit upward instead of getting stuck).

---

## State Lifecycle

```
         ┌──────────────────────────────────────┐
         │              Active State             │
         │                                       │
Start ──►│  OnEnter()                            │
         │  ┌──────────────────────────────────┐ │
         │  │  frame loop                      │ │
         │  │  Update(deltaTime)               │ │
         │  │  FixedUpdate(fixedDeltaTime)      │ │
         │  │  TryEvaluateTransitions()        │ │
         │  └──────────────────────────────────┘ │
         │  OnExit()                             │
         └──────────────────────────────────────┘
                          │
                   next state OnEnter()
```

Callbacks are optional: `null` callbacks are silently skipped using the null-conditional operator (`?.Invoke()`).

---

## Compound Exit

When a nested machine reaches `State.Exit` and the parent machine has a valid transition from the stored `SubStateMachineState`, the following sequence fires **inline** (not via `ChangeState`):

```
OnStateMachineChanged(child, parent)
lastSubState.OnExit()               // exit the last active state of the child machine
subStateMachineState.OnExit()       // exit the sub-state in the parent that held the child
newParentState.OnEnter()            // enter the new state in the parent
OnStateChanged(lastSubState, newParentState)
```

This gives full control over transition animations or cleanup at every level of nesting.

---

## Transition Evaluation Order

Each frame, after the `Update` callback of the active state, the runner evaluates:

1. **Any transitions of the parent machines** — only inside a nested machine, from the outermost one. If one fires, the nested machines are exited and nothing else is evaluated.
2. **Any transitions of the current machine** — sorted by descending priority. If the winning target is already active, it is not re-entered and lower-priority Any transitions do not preempt it, but the state-specific ones are still evaluated.
3. **State-specific transitions** — transitions from the active state, sorted by descending priority.

The priority only orders the transitions inside each group.

The first transition whose `Condition()` returns `true` wins. Remaining transitions are not evaluated that frame.

Both lists are kept sorted at insertion time, so evaluation is a single forward pass with no runtime sorting cost.

---

## Design Decisions

### Why name-based equality for `State`?

States are value objects identified by their logical role, not their reference. Name equality makes it safe to create new `State` instances across scripts or assemblies and have them match correctly in dictionaries and sets without sharing a reference.

### Why a stack for sub-machines?

A stack naturally models the push/pop semantics of nested state machine entry and exit. It avoids the complexity of a tree while supporting the most common use case: a finite depth of nested behaviours (e.g., `Gameplay → Combat → Combo`).

### Why are `Entry`, `Exit`, and `Any` singletons?

These three states have system-defined semantics that must be recognisable by the runner. Making them singletons with reserved names prevents accidental name collisions and keeps the runner's special-case logic in a single place (`if (newState == State.Exit)`).

### Why no `OnExit` callbacks during `ResetStateMachine`?

`ResetStateMachine` is designed as a hard reset — useful during scene transitions, respawns, or error recovery where the prior state's cleanup is no longer meaningful or safe to run.
