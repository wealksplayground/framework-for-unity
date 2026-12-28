# FAQ

## Q: Does the loader survive the scenes it loads?

The `SceneTransition` object does, as long as something keeps a reference to it, such as a service registered in `ServiceFactory`. The `SceneTransitionComponent` does not: a `Single` load destroys it unless its GameObject is persistent. The overlay must survive too, because `HideTransition` runs after the new scene has loaded. Use a single loader for the whole game, since the `isTransitioning` guard is per instance.

---

## Q: What happens if the scene is not in the Scene List?

The load fails cleanly. Unity logs an error and `SceneManager.LoadSceneAsync` returns a `null` operation, which the component checks: any shown overlay is revealed, the busy flag is cleared, and `OnTransitionFailed` is raised with the scene name. Add the scene to the Scene List (**File → Build Profiles**) to fix it.

---

## Q: What is the difference between `LoadSceneAsync` and `LoadAdditiveSceneAsync`?

`LoadSceneAsync` loads in `LoadSceneMode.Single`, replacing the active scene and unloading the previous one — and it can run a transition overlay. `LoadAdditiveSceneAsync` loads in `LoadSceneMode.Additive`, stacking the new scene on top of the ones already loaded (useful for menus, HUD overlays, or streamed level chunks), and always runs without a transition. Unload additively-loaded scenes with `UnloadSceneAsync`.

---

## Q: Do I need a transition to load a scene?

No. Pass `null` (the default) to `LoadSceneAsync`, or call `LoadAdditiveSceneAsync`, to load without an overlay. The transition is purely a visual layer; the load works the same way with or without it.

---

## Q: My custom transition never finishes the load. Why?

`SceneTransition` sequences the load between your two callbacks: it loads the scene only after `ShowTransition` invokes `onShowTransitionEnded`, and it clears the busy flag only after `HideTransition` invokes `onHideTransitionEnded`. If your implementation forgets to invoke a callback, the loader stalls. Make sure both `ShowTransition` and `HideTransition` invoke their callback exactly once when their animation ends.

---

## Q: Why are my `LoadSceneAsync` calls being ignored?

`LoadSceneAsync` sets an `isTransitioning` flag for the duration of a transitioned load and ignores further calls until that load completes (or fails). This prevents overlapping loads that would fight over the overlay. Wait for `OnTransitionEnded` or `OnTransitionFailed` before issuing another transitioned load.

---

## Q: When is `OnTransitionEnded` raised versus `OnTransitionFailed`?

They are mutually exclusive terminal signals for a transitioned load. `OnTransitionEnded` is raised only after the overlay is hidden and the load completed successfully. `OnTransitionFailed` is raised instead when the load (or an unload) fails; the overlay is revealed first so the screen is never left blocked. Treat `OnTransitionFailed` as the single place to handle errors.

---

## Q: Can I use it to unload a scene that was never loaded?

You can call `UnloadSceneAsync` with any name, but if the scene is not currently loaded (or the name is invalid) the operation fails and `OnTransitionFailed` is raised for that name. There is no overlay to reveal for unloads, so the failure signal fires directly.
