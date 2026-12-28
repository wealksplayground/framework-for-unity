# API Reference

## SceneTransitionComponent

```csharp
public class SceneTransitionComponent : MonoBehaviour
```

Builds the `SceneTransition` it exposes, on first access and in `Awake` at the latest. Add it through the component menu at **Wealk's Playground/Services/SceneTransition**. It does not persist across scenes or reject duplicates.

| Property | Type | Description |
|---|---|---|
| `SceneTransition` | `SceneTransition` | The scene loader built by this component. |

---

## SceneTransition

```csharp
public class SceneTransition
```

The scene loader, a plain C# class built by `SceneTransitionComponent`.

### Events

| Event | Type | Description |
|---|---|---|
| `OnTransitionStarted` | `Action` | Raised when a transitioned load begins, right before the overlay is shown. Only fires for `LoadSceneAsync` calls that supply a transition. |
| `OnTransitionEnded` | `Action` | Raised after the overlay is hidden and a transitioned load has completed successfully. |
| `OnSceneLoaded` | `Action<string>` | Raised with the scene name once a load operation completes (single, additive, or transitioned). |
| `OnSceneUnloaded` | `Action<string>` | Raised with the scene name once an unload operation completes. |
| `OnTransitionFailed` | `Action<string>` | Raised with the scene name when a load or unload operation fails. Terminal failure signal — `OnTransitionEnded` is not raised on this path. |

### Methods

| Signature | Description |
|---|---|
| `void LoadSceneAsync(string sceneName, ISceneTransition transition = null)` | Loads a scene in `LoadSceneMode.Single`, replacing the active scene. With a transition, shows the overlay, loads while covered, then hides it. Ignored while another transition is running. |
| `void LoadAdditiveSceneAsync(string sceneName)` | Loads a scene in `LoadSceneMode.Additive`, keeping the currently loaded scenes. Runs without a transition. |
| `void UnloadSceneAsync(string sceneName)` | Unloads a previously loaded scene. Raises `OnSceneUnloaded` on success and `OnTransitionFailed` when the scene is invalid or not loaded. |

#### `LoadSceneAsync`

```csharp
public void LoadSceneAsync(string sceneName, ISceneTransition transition = null)
```

| Parameter | Type | Description |
|---|---|---|
| `sceneName` | `string` | Name of the scene to load. Must be in the Scene List (**File → Build Profiles**). |
| `transition` | `ISceneTransition` | Optional overlay to show during the load. `null` loads without an overlay. |

Behaviour:

- **No-op when busy** — if a transitioned load is already in progress (`isTransitioning`), the call is ignored.
- **With a transition** — sets the busy flag, raises `OnTransitionStarted`, calls `ShowTransition`, and loads once the overlay is fully covering. On completion raises `OnSceneLoaded`, calls `HideTransition`, clears the busy flag, and raises `OnTransitionEnded`.
- **Without a transition** — loads immediately and raises `OnSceneLoaded` on completion.
- **On failure** — reveals the overlay (if any), clears the busy flag, and raises `OnTransitionFailed`. For a scene missing from the Scene List, Unity logs the error.

#### `LoadAdditiveSceneAsync`

```csharp
public void LoadAdditiveSceneAsync(string sceneName)
```

| Parameter | Type | Description |
|---|---|---|
| `sceneName` | `string` | Name of the scene to load additively. Must be in the Scene List (**File → Build Profiles**). |

Loads without an overlay and without checking the busy flag, so it also works during a transitioned load. Raises `OnSceneLoaded` on success or `OnTransitionFailed` on failure. Neither changes the busy flag, so a transitioned load in progress continues as usual.

#### `UnloadSceneAsync`

```csharp
public void UnloadSceneAsync(string sceneName)
```

| Parameter | Type | Description |
|---|---|---|
| `sceneName` | `string` | Name of the loaded scene to unload. |

Raises `OnSceneUnloaded` when the unload completes, or `OnTransitionFailed` when the scene is invalid or not currently loaded. In that case Unity throws an `ArgumentException`, which is caught and logged.

---

## ISceneTransition

```csharp
public interface ISceneTransition
```

Contract for a visual overlay that covers the screen while a scene loads. Implement it on a MonoBehaviour that animates the overlay, and pass the instance to `LoadSceneAsync`.

| Method | Description |
|---|---|
| `void ShowTransition(Action onShowTransitionEnded)` | Animates the overlay into view. Invoke `onShowTransitionEnded` once the screen is fully covered. |
| `void HideTransition(Action onHideTransitionEnded)` | Animates the overlay out of view. Invoke `onHideTransitionEnded` once the screen is fully revealed. |

> **Contract note:** both callbacks must be invoked exactly once when their animation ends. `SceneTransition` sequences the load between them — the scene is loaded after `ShowTransition` reports completion, and the busy flag is only cleared after `HideTransition` reports completion. An implementation that never invokes its callback leaves the loader stuck.
