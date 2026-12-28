# API Reference

## `State`

**Namespace:** `WealksPlayground.Systems.StateMachine.Runtime.States`

Represents a single node in a finite state machine, identified by name.

### Static Properties

| Property | Type | Description |
|---|---|---|
| `State.Any` | `State` | Source state for transitions that can fire from any active state, including the states of nested machines. A transition whose target is already active does not re-enter it. |
| `State.Entry` | `State` | Implicit entry point of every state machine. Transitions from Entry determine the first real state. |
| `State.Exit` | `State` | Transitioning to Exit signals the runner to exit the current machine. |

### Instance Properties

| Property | Type | Description |
|---|---|---|
| `Name` | `string` | Unique identifier within the machine. Used for equality. |
| `OnEnter` | `Action` | Invoked when the state is entered. May be `null`. |
| `Update` | `Action<float>` | Invoked each frame with `deltaTime` while active. May be `null`. |
| `FixedUpdate` | `Action<float>` | Invoked each physics step with `fixedDeltaTime` while active. May be `null`. |
| `OnExit` | `Action` | Invoked when the state is exited. May be `null`. |

### Constructor

```csharp
State(string name, Action onEnter = null, Action<float> update = null,
      Action<float> fixedUpdate = null, Action onExit = null)
```

### Equality

Two `State` instances are equal if their `Name` properties match using ordinal string comparison. `==`, `!=`, `Equals`, and `GetHashCode` are all implemented.

---

## `SubStateMachineState`

**Namespace:** `WealksPlayground.Systems.StateMachine.Runtime.States`  
**Inherits:** `State`

A state that, when entered, activates a nested `StateMachine`. `Update` and `FixedUpdate` are always `null`; the nested machine's active state drives updates.

### Properties

| Property | Type | Description |
|---|---|---|
| `StateMachine` | `StateMachine` | The nested machine executed while this state is active. |

### Constructor

```csharp
SubStateMachineState(StateMachine stateMachine,
                     Action onEnter = null, Action onExit = null)
```

The state's `Name` is taken from `stateMachine.Name`.

---

## `StateMachine`

**Namespace:** `WealksPlayground.Systems.StateMachine.Runtime`

Defines FSM topology: the set of valid states and the directed transitions between them. Carries no runtime state.

### Properties

| Property | Type | Description |
|---|---|---|
| `Name` | `string` | Human-readable name used in debug output and events. |

### Constructor

```csharp
StateMachine(string name)
```

`State.Entry`, `State.Exit`, and `State.Any` are pre-registered automatically.

### Methods

#### `TryAddState`

```csharp
bool TryAddState(State state)
```

Registers a state. Returns `false` and logs an error if the state is `null`, if one with the same name already exists or if the name is one of the reserved ones: `Any`, `Entry` and `Exit`.

#### `TryAddTransition`

```csharp
bool TryAddTransition(State from, State to, Func<bool> condition, int priority = 0)
```

Adds a transition. Both states must be registered; `to` cannot be `State.Any`. Returns `false` and logs an error on any validation failure. Transitions from the same source are kept sorted by descending priority.

---

## `StateMachineRunner`

**Namespace:** `WealksPlayground.Systems.StateMachine.Runtime`

Executes a `StateMachine` and manages nested sub-machines via an internal stack.

### Events

| Event | Signature | Description |
|---|---|---|
| `OnStateMachineChanged` | `Action<StateMachine, StateMachine>` | Fired when the runner enters or leaves a nested machine. Args: previous, next. `Start`, `ResetStateMachine` and the end of the root machine do not fire it. |
| `OnStateChanged` | `Action<State, State>` | Fired when the active state changes. Args: previous (may be `null`), next. |

### Properties

| Property | Type | Description |
|---|---|---|
| `CurrentStateMachine` | `StateMachine` | The currently executing machine, or `null` if uninitialized. |
| `CurrentState` | `State` | The currently active state, or `null` if uninitialized. |
| `IsInitialized` | `bool` | `true` after `Start` is called and before the root machine exits. |

### Constructor

```csharp
StateMachineRunner()
```

### Methods

#### `Start`

```csharp
void Start(StateMachine initialStateMachine)
```

Starts execution of `initialStateMachine` and immediately evaluates its `Entry` transition. Logs an error and does nothing if `initialStateMachine` is `null` or the runner is already running. Because reaching `State.Exit` on the root machine resets the runner (`IsInitialized` returns to `false`, the stack is cleared, and `CurrentStateMachine`/`CurrentState` become `null`), `Start` may be called again afterwards to run the same or a different machine — the runner is reusable across runs.

#### `Update`

```csharp
void Update(float deltaTime)
```

Invokes the active state's `Update` callback, then evaluates transitions: first the `State.Any` ones of the parent machines, then the ones of the current machine. Does nothing if not initialized. Call from `MonoBehaviour.Update`. A transition that targets `State.Exit` unwinds the current machine (resuming the parent, or terminating and resetting the runner at the root).

#### `FixedUpdate`

```csharp
void FixedUpdate(float fixedDeltaTime)
```

Invokes the active state's `FixedUpdate` callback. Call from `MonoBehaviour.FixedUpdate`.

#### `ResetStateMachine`

```csharp
void ResetStateMachine()
```

Hard-resets the runner to the root machine without invoking any `OnExit` callbacks. Logs an error if not initialized.
