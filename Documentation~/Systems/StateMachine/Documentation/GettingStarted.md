# Getting Started

This guide walks through setting up the StateMachine system from scratch inside a Unity MonoBehaviour.

---

## Step 1 — Create States

Create a `State` for each logical behaviour. Each state accepts optional callbacks:

```csharp
using UnityEngine;
using WealksPlayground.Systems.StateMachine.Runtime.States;

var idle = new State(
    name:       "Idle",
    onEnter:    () => animator.Play("Idle"),
    update:     dt => { /* poll for input */ },
    onExit:     () => Debug.Log("Leaving Idle")
);

var run = new State(
    name:    "Run",
    onEnter: () => animator.Play("Run"),
    update:  dt => transform.Translate(Vector3.forward * speed * dt)
);

var jump = new State(
    name:    "Jump",
    onEnter: () => rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse)
);
```

Any callback you don't need can be omitted — it defaults to `null` and is silently skipped.

---

## Step 2 — Build the `StateMachine`

Create a `StateMachine`, register your states, then add transitions. `State.Entry`, `State.Exit`, and `State.Any` are pre-registered.

```csharp
using WealksPlayground.Systems.StateMachine.Runtime;
using WealksPlayground.Systems.StateMachine.Runtime.States;

var fsm = new StateMachine("Player");

fsm.TryAddState(idle);
fsm.TryAddState(run);
fsm.TryAddState(jump);

// Entry → Idle (unconditional — evaluated once on Start)
fsm.TryAddTransition(State.Entry, idle, () => true);

// Idle ↔ Run
fsm.TryAddTransition(idle, run,  () => isMoving);
fsm.TryAddTransition(run,  idle, () => !isMoving);

// Any → Jump (Any transitions are evaluated first; the priority orders them among themselves)
fsm.TryAddTransition(State.Any, jump, () => jumpPressed, priority: 10);
fsm.TryAddTransition(jump, idle, () => isGrounded);
```

`TryAddTransition` returns `false` and logs an error if validation fails (unknown state, null condition, etc.).

---

## Step 3 — Create the Runner and Call `Start`

```csharp
using UnityEngine;
using WealksPlayground.Systems.StateMachine.Runtime;

private StateMachineRunner runner;

private void Awake() {
    // ... (build fsm as above) ...

    runner = new StateMachineRunner();
    runner.OnStateChanged += (from, to) =>
        Debug.Log($"State: {from?.Name} → {to.Name}");

    runner.Start(fsm);
}
```

`Start` immediately evaluates transitions from `State.Entry`, so with an unconditional one the runner is in a real state before the first `Update`. If no condition is true, it waits in `State.Entry` and evaluates them again on each `Update`.

---

## Step 4 — Drive the Runner from the MonoBehaviour

```csharp
private void Update() {
    // Update your condition variables first, then tick the runner.
    isMoving    = inputVector.magnitude > 0.1f;
    jumpPressed = Keyboard.current.spaceKey.wasPressedThisFrame; // using UnityEngine.InputSystem;
    isGrounded  = Physics.CheckSphere(groundCheck.position, 0.2f, groundMask);

    runner.Update(Time.deltaTime);
}

private void FixedUpdate() {
    runner.FixedUpdate(Time.fixedDeltaTime);
}
```

Always update your condition variables **before** calling `runner.Update` so transitions evaluate against the latest frame data.

---

## Step 5 — Use Sub-State Machines

Sub-state machines let you nest an entire FSM inside a single state of a parent machine.

### 5.1 — Create the child machine

```csharp
var attack1 = new State("Attack1", onEnter: () => animator.Play("Attack1"));
var attack2 = new State("Attack2", onEnter: () => animator.Play("Attack2"));

var combatFsm = new StateMachine("Combat");
combatFsm.TryAddState(attack1);
combatFsm.TryAddState(attack2);

combatFsm.TryAddTransition(State.Entry, attack1, () => true);
combatFsm.TryAddTransition(attack1, attack2, () => comboPressed);
// Exit combat when no longer attacking
combatFsm.TryAddTransition(attack1, State.Exit, () => !isAttacking);
combatFsm.TryAddTransition(attack2, State.Exit, () => !isAttacking);
```

### 5.2 — Wrap it in a `SubStateMachineState` and add it to the parent

```csharp
var combatState = new SubStateMachineState(
    stateMachine: combatFsm,
    onEnter:      () => Debug.Log("Entering combat"),
    onExit:       () => Debug.Log("Leaving combat")
);

// Register the sub-state in the parent machine
fsm.TryAddState(combatState);
fsm.TryAddTransition(idle, combatState, () => isAttacking);

// After combat exits, return to idle
fsm.TryAddTransition(combatState, idle, () => true);
```

When the runner transitions to `combatState`, it activates `combatFsm` and starts ticking it. When `combatFsm` reaches `State.Exit`, the runner unwinds back to the parent and evaluates transitions from `combatState`.

### 5.3 — Resetting

To restart everything from scratch (e.g., on player respawn):

```csharp
runner.ResetStateMachine();
```

This unwinds the stack, discards nested contexts, and re-enters the root machine from `State.Entry`. No `OnExit` callbacks are fired.
