# SceneTransition

A scene loader that loads and unloads Unity scenes asynchronously, optionally covering the screen with a custom overlay while the load runs. Supply any `ISceneTransition` implementation to animate the screen out before the load and back in once it finishes.

---

## Features

- **Async scene loading** — loads scenes through `SceneManager.LoadSceneAsync` without blocking the main thread.
- **Single and additive modes** — replace the active scene or stack a new one on top of the loaded scenes.
- **Async unloading** — unload any previously loaded scene and get notified when it completes.
- **Pluggable overlays** — drive any transition animation through the `ISceneTransition` contract; the load runs while the screen is covered.
- **Event-driven** — hook `OnTransitionStarted`, `OnTransitionEnded`, `OnSceneLoaded`, `OnSceneUnloaded`, and `OnTransitionFailed` to react to every stage.
- **Re-entrancy guard** — a transitioned load in progress ignores new `LoadSceneAsync` calls until it finishes.
- **Safe failure handling** — an invalid or missing scene never leaves the overlay stuck; it is revealed again and `OnTransitionFailed` is raised.
- **Plain C# loader** — `SceneTransitionComponent` builds the `SceneTransition`, which can then be exposed as a service through `ServiceFactory`.

---

## Requirements

- Unity **6000.3** or later.

---

## Quick Start

```csharp
using WealksPlayground.Components.SceneTransition.Runtime;
using UnityEngine;

public class MenuController : MonoBehaviour {
    [SerializeField]
    private SceneTransitionComponent sceneTransitionComponent;

    [SerializeField]
    private FadeTransition fadeTransition; // your MonoBehaviour implementing ISceneTransition, on a persistent GameObject

    private SceneTransition sceneTransition;

    private void Awake() => sceneTransition = sceneTransitionComponent.SceneTransition;

    private void OnEnable() {
        sceneTransition.OnSceneLoaded += HandleSceneLoaded;
        sceneTransition.OnTransitionFailed += HandleTransitionFailed;
    }

    private void OnDisable() {
        sceneTransition.OnSceneLoaded -= HandleSceneLoaded;
        sceneTransition.OnTransitionFailed -= HandleTransitionFailed;
    }

    public void StartGame() {
        // Show the overlay, load "Level01" while covered, then hide the overlay.
        sceneTransition.LoadSceneAsync("Level01", fadeTransition);
    }

    private void HandleSceneLoaded(string sceneName) => Debug.Log($"Loaded {sceneName}");
    private void HandleTransitionFailed(string sceneName) => Debug.LogError($"Failed to load {sceneName}");
}
```

`LoadSceneAsync` destroys the objects of the previous scene before it raises `OnSceneLoaded`. The overlay and the objects that listen to that event must be on persistent GameObjects.

---

## Documentation

| Document | Description |
|---|---|
| [Architecture](Documentation/Architecture.md) | Execution flow, failure path, and design decisions |
| [API Reference](Documentation/API.md) | Full public API with events, methods, and the interface |
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step guide with code examples |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |

---

## License

[MIT](LICENSE.md)
