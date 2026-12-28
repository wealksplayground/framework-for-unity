# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-12-31

### Added

- `State` class with optional `OnEnter`, `Update`, `FixedUpdate`, and `OnExit` callbacks.
- Three built-in singleton states: `State.Any`, `State.Entry`, and `State.Exit`.
- Name-based equality on `State` (`Equals`, `==`, `!=`, `GetHashCode`) using ordinal string comparison.
- `SubStateMachineState` for nesting a child `StateMachine` inside a parent state.
- `StateMachine` for defining FSM topology (states + transitions) independently of runtime execution.
- Priority-ordered transitions via `TryAddTransition` with an optional `priority` parameter.
- `Any` transitions evaluated globally each frame before state-specific ones.
- `StateMachineRunner` for driving a `StateMachine` (or nested hierarchy) through its lifecycle.
- `CurrentStateMachine`, `CurrentState`, and `IsInitialized` inspection properties on `StateMachineRunner`.
- Stack-based sub-machine management with a root sentinel context.
- Compound exit sequence: `lastSubState.OnExit → subStateMachineState.OnExit → newParentState.OnEnter`.
- `OnStateMachineChanged` and `OnStateChanged` events on `StateMachineRunner`.
- `ResetStateMachine` for hard-resetting the runner to the root machine.
- Reset of the `StateMachineRunner` when the root machine reaches `State.Exit`, so the same runner instance can be started again with `Start`. `CurrentStateMachine` and `CurrentState` are `null` while the runner is not initialized.
