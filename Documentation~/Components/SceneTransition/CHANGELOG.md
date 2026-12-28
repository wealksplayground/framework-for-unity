# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `SceneTransition` class — plain C# loader that loads and unloads scenes asynchronously.
- `SceneTransitionComponent` MonoBehaviour — builds and exposes the `SceneTransition`.
- `LoadSceneAsync(string, ISceneTransition)` — loads a scene in `Single` mode, optionally covered by a transition overlay.
- `LoadAdditiveSceneAsync(string)` — loads a scene in `Additive` mode without a transition.
- `UnloadSceneAsync(string)` — unloads a previously loaded scene.
- `ISceneTransition` interface — `ShowTransition` and `HideTransition` contract for pluggable overlay animations.
- `OnTransitionStarted` event — raised when a transitioned load begins, before the overlay is shown.
- `OnTransitionEnded` event — raised after the overlay is hidden and a transitioned load completes.
- `OnSceneLoaded` event — raised with the scene name once a load operation completes.
- `OnSceneUnloaded` event — raised with the scene name once an unload operation completes.
- `OnTransitionFailed` event — raised with the scene name when a load or unload operation fails.
- Failure handling that reveals the overlay and raises `OnTransitionFailed` for invalid or not-loaded scenes, including the `ArgumentException` that Unity throws when it unloads a scene that is not loaded.
