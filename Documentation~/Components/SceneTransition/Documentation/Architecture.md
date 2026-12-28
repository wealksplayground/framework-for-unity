# Architecture

## Overview

`SceneTransition` is a **plain C# class**, built by the `SceneTransitionComponent` MonoBehaviour, that wraps Unity's `SceneManager` async API and coordinates it with an optional on-screen overlay. It owns no visuals of its own — the animation is delegated to any object implementing `ISceneTransition`, so the same loader works with a fade, a wipe, a loading screen, or nothing at all.

Only one loader is meant to be used, but the module does not enforce it. Uniqueness comes from registering it as a service in `ServiceFactory`, as with the `Localizer`, `Logger` and `Project` modules.

---

## Responsibilities

```mermaid
flowchart TB
    Caller["Caller (MonoBehaviour)"] -->|LoadSceneAsync / UnloadSceneAsync| ST["SceneTransition"]
    ST -->|ShowTransition / HideTransition| IST["ISceneTransition (overlay)"]
    ST -->|LoadSceneAsync / UnloadSceneAsync| SM["UnityEngine.SceneManagement.SceneManager"]
    ST -->|events| Caller
```

- **`SceneTransitionComponent`** — builds and exposes the `SceneTransition`.
- **`SceneTransition`** — sequences the overlay and the scene operation, guards against re-entrancy, and raises lifecycle events.
- **`ISceneTransition`** — animates the overlay in and out; it never touches `SceneManager`.
- **`SceneManager`** — performs the actual asynchronous load or unload.

---

## Execution Flow — transitioned load (happy path)

`LoadSceneAsync(sceneName, transition)` with a non-null transition, while no other transition is running:

```
LoadSceneAsync(sceneName, transition)
  ├── isTransitioning = true
  ├── OnTransitionStarted?.Invoke()
  └── transition.ShowTransition(onShowEnded)      ← screen animates to fully covered
        └── ExecuteLoadAsync(sceneName, Single, transition)
              └── SceneManager.LoadSceneAsync(sceneName, Single)
                    └── operation.completed:
                          ├── OnSceneLoaded?.Invoke(sceneName)
                          └── transition.HideTransition(onHideEnded)   ← screen animates to revealed
                                ├── isTransitioning = false
                                └── OnTransitionEnded?.Invoke()
```

The overlay is fully opaque before the load starts and fully hidden only after it completes, so the swap between scenes is never visible.

A load with no transition (`transition == null`, or `LoadAdditiveSceneAsync`) skips the overlay steps and simply raises `OnSceneLoaded` when the operation completes.

---

## Execution Flow — failed load

`SceneManager.LoadSceneAsync` can fail for an invalid scene or one missing from the Scene List. For a scene missing from the Scene List, Unity logs its own error and returns a `null` `AsyncOperation`. An `ArgumentException` is also caught and logged. Both cases funnel into `HandleLoadFailed`:

```
ExecuteLoadAsync(sceneName, mode, transition)
  ├── try SceneManager.LoadSceneAsync(...)
  │     catch ArgumentException → Debug.LogError → HandleLoadFailed(sceneName, transition)
  └── if operation == null → HandleLoadFailed(sceneName, transition)

HandleLoadFailed(sceneName, transition)
  ├── if transition != null:
  │     transition.HideTransition(() => {
  │         isTransitioning = false;
  │         OnTransitionFailed?.Invoke(sceneName);
  │     })
  └── else:
        isTransitioning = false;
        OnTransitionFailed?.Invoke(sceneName);
```

`HandleLoadFailed` always reveals a shown overlay before raising `OnTransitionFailed`, so a failed load never leaves the screen permanently blocked. `UnloadSceneAsync` follows the same defensive pattern but has no overlay to reveal — it raises `OnTransitionFailed` directly.

---

## Design Decisions

### Why is the loader not a MonoBehaviour?

The loader keeps no scene state, only an `isTransitioning` flag and its events, so it does not need a GameObject to run. Its reference stays valid after a `Single` load destroys the component that built it. The re-entrancy guard is per instance, so share one loader instead of creating several.

### Why is `OnTransitionFailed` the terminal failure signal?

A load or unload has exactly one of two outcomes: success, reported by `OnSceneLoaded` / `OnSceneUnloaded`, or failure, reported by `OnTransitionFailed`. On the failure path `OnTransitionEnded` is deliberately **not** raised, so listeners can treat `OnTransitionEnded` as "a transitioned load finished cleanly" and `OnTransitionFailed` as the single place to handle errors. `isTransitioning` is reset on both paths, so the loader is always ready for the next request.

### Why guard `ArgumentException` around the `SceneManager` calls?

The two calls do not fail in the same way: `LoadSceneAsync` returns `null` for a scene missing from the Scene List, and `UnloadSceneAsync` throws an `ArgumentException` for a scene that is not loaded. Checking both on both calls gives the component a single failure contract: `OnTransitionFailed` fires — never an unhandled exception that would abort the caller — and a failed load also reveals the overlay.

### Why delegate the animation to `ISceneTransition`?

Separating the *what* (load a scene) from the *how* (cover the screen) keeps `SceneTransition` free of any UI or animation dependency. Any overlay — fade, slide, spinner — implements two methods and plugs in, and the loader simply sequences the load between the two callbacks.
