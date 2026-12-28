# Architecture

## Overview

The Possession module is built from **two interfaces** and **one example controller**, all **pure C# types** — no `MonoBehaviour`, no `ScriptableObject`:

- `IController` — the side that takes control.
- `IPawn` — the side that is controlled (the pawn).
- `PossessionController` — a reference `IController` that possesses a single pawn at a time.

The model mirrors Unreal Engine's controller/pawn possession: a controller owns at most one pawn, and taking control of a new pawn releases the previous one automatically.

---

## Class Structure

```mermaid
classDiagram
    direction LR

    class IController {
        <<interface>>
        +IPawn Pawn
        +Possess(IPawn possessable) bool
        +Unpossess()
    }

    class IPawn {
        <<interface>>
        +OnPossessed(IController controller)
        +OnUnpossessed(IController controller)
    }

    class PossessionController {
        +IPawn Pawn
        -IPawn possessed
        -bool isTransitioning
        +Possess(IPawn possessable) bool
        +Unpossess()
    }

    PossessionController ..|> IController
    IController ..> IPawn : possesses
    IPawn ..> IController : notified by
```

---

## Possession Flow

`Possess` establishes the single invariant of the module: `possessed` always reflects the pawn currently under control, and every pawn is notified in balanced `OnPossessed` / `OnUnpossessed` pairs.

```
Possess(newPawn)
  ├── newPawn == null            → return false
  ├── newPawn == possessed       → return true      (idempotent, no callbacks)
  ├── isTransitioning            → return false      (reentrant request rejected)
  ├── isTransitioning = true
  ├── previous = possessed
  ├── possessed = newPawn                            (state updated before callbacks)
  ├── previous?.OnUnpossessed(this)                  (release the old pawn first)
  ├── newPawn.OnPossessed(this)                      (then possess the new one)
  └── isTransitioning = false → return true
```

`Unpossess` follows the same shape without a new pawn: it captures the current pawn, clears the field, and fires `OnUnpossessed`.

---

## Design Decisions

### Why update the field before firing callbacks?

`possessed` is assigned the final value **before** any callback runs, so it is the single source of truth throughout the transition. A pawn reading `controller.Pawn` inside its own `OnUnpossessed` correctly sees that it is no longer the possessed pawn.

### Why reject reentrant possession changes?

A callback is arbitrary user code — a pawn's `OnUnpossessed` might try to possess another pawn. If that reentrant call were allowed to run mid-transition, it would replace the pawn that the outer call had just assigned, and the outer call would then notify `OnPossessed` to a pawn that the controller no longer holds. The `isTransitioning` guard rejects reentrant `Possess` (returns `false`) and ignores reentrant `Unpossess`, so each possession change completes before another one starts. To change possession in response to a callback, defer it to the next frame or a follow-up call.

### Why interfaces instead of a base class?

Pawns are usually `MonoBehaviour`s that already derive from another base. Implementing `IPawn` lets any component become possessable without inheritance constraints, and controllers depend only on `IController` / `IPawn` — never on the concrete `PossessionController`.

### Why pure C# classes?

Keeping the types free of `MonoBehaviour` makes them testable and lifecycle-agnostic. A controller can live inside a `MonoBehaviour`, a service, or a plain gameplay object, and possession has no dependency on Unity's update loop.
