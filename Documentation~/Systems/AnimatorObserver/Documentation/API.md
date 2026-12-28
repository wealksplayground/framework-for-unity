# API Reference

Namespace: `WealksPlayground.Systems.AnimatorObserver.Runtime`

---

## Class `AnimatorObserver`

A pure C# observation wrapper for Unity's `Animator` component.

---

### Constructor

#### `AnimatorObserver(Animator animator)`

Creates a new instance bound to the given `Animator`.

| Parameter | Type | Description |
|---|---|---|
| `animator` | `UnityEngine.Animator` | The Animator component to observe. Must not be `null` at the time `Start()` is called. |

---

### Properties

#### `bool IsInitialized`

`get` only.

Returns `true` after `Start()` has been called successfully. `Update()` is a no-op while this is `false`.

---

### Methods

#### `void Start()`

Initializes the observer by capturing the current `AnimatorStateInfo` for every Animator layer.

- Must be called once before the first `Update()`.
- Logs an error and aborts if the bound `Animator` is `null`.
- Sets `IsInitialized` to `true` on success.

#### `void Update()`

Samples each Animator layer and raises events for any detected state changes or loop iterations.

- Must be called every frame (e.g., from `MonoBehaviour.Update()`).
- Does nothing if `IsInitialized` is `false`.

---

### Events

#### `event Action<int, AnimatorStateInfo, AnimatorStateInfo> OnAnimationStateChanged`

Raised when the active animation state on a layer changes to a different state. During a transition, Unity still reports the previous state as the active one, so the event arrives when the transition ends.

| Argument | Type | Description |
|---|---|---|
| `layerIndex` | `int` | Zero-based index of the Animator layer where the change occurred. |
| `previousState` | `AnimatorStateInfo` | The state that was playing during the previous frame. |
| `currentState` | `AnimatorStateInfo` | The state now playing in the current frame. |

#### `event Action<int, AnimatorStateInfo, int> OnAnimationLoopStarted`

Raised when a looping animation state completes one or more full iterations in a single frame.

| Argument | Type | Description |
|---|---|---|
| `layerIndex` | `int` | Zero-based index of the Animator layer where the loop was detected. |
| `currentState` | `AnimatorStateInfo` | The looping state that advanced past a whole-cycle boundary. |
| `loopCount` | `int` | Number of full loops completed this frame. Typically `1`; may be higher on very low frame rates or very short animations. |
