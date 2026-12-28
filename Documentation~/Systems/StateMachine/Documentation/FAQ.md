# FAQ

## General

### Q: Can I reuse the same `StateMachine` instance across multiple characters?

**Yes, if they can share the callbacks and the conditions.** `StateMachine` is a pure topology object — it stores no runtime state — so several `StateMachineRunner` instances can reference the same one. But the callbacks live in the registered `State` objects and the conditions in the transitions, and neither receives the character. When they use data of each character, build one `StateMachine` per character, for example in a method that creates it.

---

### Q: Can two states have the same name?

**No.** States are identified by name, and `TryAddState` rejects duplicates. If you need two states with similar roles (e.g., two idle variants), give them distinct names such as `"IdleArmed"` and `"IdleUnarmed"`.

---

### Q: Does the runner call `OnExit` on the current state before switching?

**Yes.** `ChangeState` always invokes `state?.OnExit?.Invoke()` before assigning the new state and calling `newState.OnEnter?.Invoke()`. The only exception is `ResetStateMachine`, which performs a hard reset without invoking any exit callbacks.

---

### Q: Can I restart the runner after its root machine has exited?

**Yes.** When the root machine reaches `State.Exit`, the runner resets automatically: the active machine and state are cleared, the stack is emptied, and `IsInitialized` returns to `false`. You can then call `Start` again on the same `StateMachineRunner` instance to run the same or a different `StateMachine` from `State.Entry` — no new runner allocation is required. This differs from `ResetStateMachine`, which restarts the *current* root machine on demand while it is still running.

---

## Transitions

### Q: What happens if multiple transitions are true in the same frame?

Only the first one fires. `State.Any` transitions are evaluated before the ones of the active state, whatever their priority. Transitions from the same source state are sorted by descending `priority` at insertion time. Among transitions with equal priority, the one added first wins.

---

### Q: When should I use `State.Any` transitions?

Use `State.Any` for global interrupts that should preempt any currently active state — for example, a "Death" state triggered when health reaches zero, or an emergency "Stunned" state. They are always evaluated before state-specific transitions; the `priority` decides which one wins when several `State.Any` transitions are possible.

```csharp
fsm.TryAddTransition(State.Any, dead, () => health <= 0, priority: 100);
```

---

### Q: Can I transition from `State.Entry` directly to `State.Exit`?

**Yes.** The `Entry` transition is resolved inside `EnterStateMachine`, and when it targets `State.Exit` the runner runs the same unwind logic (`ExitStateMachine`) immediately. For a nested machine this resumes the parent through its transition from the stored `SubStateMachineState` (or keeps popping toward the root); for the root machine it finalizes execution and resets the runner, so `IsInitialized` becomes `false` and `Start` can be called again. A parent `SubStateMachineState → Exit` transition evaluated while a child is unwinding works the same way.

---

## Sub-State Machines

### Q: Can I nest sub-machines more than one level deep?

**Yes.** The runner uses a stack, so nesting depth is only limited by available memory. Each `SubStateMachineState` push adds one frame to the stack.

---

### Q: What is the exact exit sequence when a nested machine reaches `State.Exit`?

The runner looks for the nearest parent context that has a valid transition from its stored `SubStateMachineState`. When found, it fires:

1. `lastSubState.OnExit()` — the last active state inside the child machine.
2. `subStateMachineState.OnExit()` — the `SubStateMachineState` in the parent.
3. `newParentState.OnEnter()` — the new state in the parent machine.

The levels without a valid transition are also exited on the way: the `OnExit` of their `SubStateMachineState` is called. If no parent has a valid transition, the runner continues popping until it reaches the root sentinel, at which point the root machine terminates: the runner resets (`IsInitialized` becomes `false`, `CurrentStateMachine`/`CurrentState` become `null`, the stack is cleared) and can be started again with `Start`.

---

### Q: Why does `SubStateMachineState` not support `Update` or `FixedUpdate` callbacks?

Because the nested machine's active state is responsible for per-frame logic while the sub-machine is running. Allowing `Update` on the `SubStateMachineState` itself would create ambiguity about execution order and ownership. Use `OnEnter`/`OnExit` for setup and teardown logic.
