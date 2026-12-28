# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `AnimatorObserver` pure C# class for observing Unity `Animator` state.
- `OnAnimationStateChanged` event — fired when the active state on a layer changes.
- `OnAnimationLoopStarted` event — fired when a looping state completes a full iteration.
- `IsInitialized` property to safely guard against usage before `Start()` is called.
- Multi-layer support: all Animator layers are tracked independently.
- `Start()` / `Update()` lifecycle methods for integration into any `MonoBehaviour`.
