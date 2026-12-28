# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `IController` interface — possesses a single `IPawn` at a time and exposes the currently possessed pawn.
- `IPawn` interface — receives `OnPossessed` and `OnUnpossessed` callbacks from the controlling `IController`.
- `PossessionController` — example `IController` following an Unreal-style possession model.
- `Possess` — takes control of a pawn, releasing the previous one first; idempotent and null-safe.
- `Unpossess` — releases the currently possessed pawn, if any.
- Reentrancy guard — possession changes requested from within a callback are rejected to keep the controller state consistent.
