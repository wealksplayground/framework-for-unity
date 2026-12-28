# StateMachine

A code-driven finite state machine (FSM) system for Unity with support for nested sub-state machines, priority-based transitions, and special built-in states.

## Features

- **Topology / execution separation** — `StateMachine` defines states and transitions; `StateMachineRunner` owns all runtime state. The same topology object can be reused across multiple runners.
- **Nested sub-state machines** — Enter a child `StateMachine` from any state using `SubStateMachineState`. The runner manages the hierarchy via an internal stack, allowing arbitrary nesting depth.
- **Any transitions** — Transitions from `State.Any` are evaluated every frame regardless of which state is active, also inside nested machines, enabling global interrupts.
- **Priority ordering** — Transitions from the same source are sorted by descending priority at insertion time. The first truthy condition wins.
- **Compound exit lifecycle** — Exiting a sub-machine fires `lastSubState.OnExit → subStateMachineState.OnExit → newParentState.OnEnter` in one atomic sequence.
- **`ResetStateMachine`** — Unwinds the entire stack back to the root machine and re-evaluates its entry transition without invoking any exit callbacks.

## Requirements

- Unity 6000.3 or higher
- No additional packages required

## Quick Start

```csharp
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Systems.StateMachine.Runtime;
using WealksPlayground.Systems.StateMachine.Runtime.States;

public class PlayerController : MonoBehaviour {
    private StateMachineRunner runner;
    private bool isGrounded;
    private bool jumpPressed;

    private void Awake() {
        // 1. Create states
        var idle  = new State("Idle",  onEnter: () => Debug.Log("Enter Idle"));
        var jump  = new State("Jump",  onEnter: () => Debug.Log("Enter Jump"));
        var fall  = new State("Fall",  onEnter: () => Debug.Log("Enter Fall"));

        // 2. Build the topology
        var fsm = new StateMachine("Player");
        fsm.TryAddState(idle);
        fsm.TryAddState(jump);
        fsm.TryAddState(fall);

        fsm.TryAddTransition(State.Entry, idle, () => true);
        fsm.TryAddTransition(idle, jump,  () => jumpPressed, priority: 1);
        fsm.TryAddTransition(jump, fall,  () => !isGrounded);
        fsm.TryAddTransition(fall, idle,  () => isGrounded);

        // 3. Start the runner
        runner = new StateMachineRunner();
        runner.OnStateChanged += (from, to) => Debug.Log($"{from?.Name} → {to.Name}");
        runner.Start(fsm);
    }

    private void Update() {
        isGrounded  = /* your ground check */ true;
        jumpPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
        runner.Update(Time.deltaTime);
    }

    private void FixedUpdate() => runner.FixedUpdate(Time.fixedDeltaTime);
}
```

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | System design, class diagram, lifecycle, and design decisions |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide including sub-state machines |
| [API Reference](Documentation/API.md) | Full public API for all classes |
| [FAQ](Documentation/FAQ.md) | Answers to common questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

## License

[MIT](LICENSE.md)
