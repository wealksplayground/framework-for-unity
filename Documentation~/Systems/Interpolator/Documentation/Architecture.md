# Architecture

## Overview

`Interpolator` is a **pure C# class** — no `MonoBehaviour`, no `ScriptableObject`. It owns a dictionary, a list for each loop and two working lists, and must be driven manually from a `MonoBehaviour` by calling `Update(Time.deltaTime)` from `Update` and `FixedUpdate(Time.fixedDeltaTime)` from `FixedUpdate`.

Every interpolation is identified by a **unique string key**. The `Interpolator` stores it in a `Dictionary<string, IInterpolation>` for O(1) lookup, and in a time-typed `List<IInterpolation>` for frame-ordered evaluation.

---

## Class Hierarchy

```mermaid
classDiagram
    direction TB

    class IInterpolation {
        <<interface>>
        +string Key
        +bool IsCompleted
        +bool IsPaused
        +Pause()
        +Resume()
        +Interpolate(float time)
        +Complete()
    }

    class Interpolation~T~ {
        <<abstract>>
        +string Key
        +bool IsPaused
        +bool IsCompleted*
        #T FinalValue*
        +Interpolate(float deltaTime)
        +Pause()
        +Resume()
        +Complete()
        #Evaluate(float deltaTime)*
    }

    class StatefulInterpolation~T~ {
        <<abstract>>
        #SetFrom(T value)
        #Evaluate(float deltaTime)
        #Evaluate(T from, T to, float deltaTime)*
    }

    class TimeInterpolation~T~ {
        <<abstract>>
        +bool IsCompleted
        #Evaluate(T from, T to, float deltaTime)
        #Interpolate(T from, T to, float t)*
    }

    class SpeedInterpolation~T~ {
        <<abstract>>
        +bool IsCompleted
        #Evaluate(T from, T to, float deltaTime)
        #Interpolate(T from, T to, float v)*
        #CalculateDistance(T current, T target)*
    }

    IInterpolation <|.. Interpolation~T~
    Interpolation~T~ <|-- StatefulInterpolation~T~
    StatefulInterpolation~T~ <|-- TimeInterpolation~T~
    StatefulInterpolation~T~ <|-- SpeedInterpolation~T~

    TimeInterpolation~T~ <|-- FloatLerpInterpolation
    TimeInterpolation~T~ <|-- FloatLerpAngleInterpolation
    TimeInterpolation~T~ <|-- IntLerpInterpolation
    TimeInterpolation~T~ <|-- Vector2LerpInterpolation
    TimeInterpolation~T~ <|-- Vector3LerpInterpolation
    TimeInterpolation~T~ <|-- Vector3SlerpInterpolation
    TimeInterpolation~T~ <|-- QuaternionSlerpInterpolation
    TimeInterpolation~T~ <|-- ColorLerpInterpolation

    SpeedInterpolation~T~ <|-- FloatMoveTowardsInterpolation
    SpeedInterpolation~T~ <|-- Vector2MoveTowardsInterpolation
    SpeedInterpolation~T~ <|-- Vector3MoveTowardsInterpolation
    SpeedInterpolation~T~ <|-- QuaternionRotateTowardsInterpolation

    Interpolation~T~ <|-- FloatSmoothDampInterpolation
    Interpolation~T~ <|-- Vector2SmoothDampInterpolation
    Interpolation~T~ <|-- Vector3SmoothDampInterpolation
    Interpolation~T~ <|-- IntMoveTowardsInterpolation
    Interpolation~T~ <|-- IntSmoothDampInterpolation
```

---

## Three Interpolation Families

### 1. TimeInterpolation (fixed duration + optional curve)

Accumulates `elapsedTime` each step. Normalizes it to `[0, 1]`, optionally evaluates an `AnimationCurve`, optionally clamps the result, then delegates to the concrete `Interpolate(from, to, t)`. Completes when `elapsedTime >= Duration`.

### 2. SpeedInterpolation (constant speed)

Each step calls `Interpolate(from, to, speed * deltaTime)`, recalculates the remaining distance via `CalculateDistance`, and advances the mutable `from` value with `SetFrom`. Completes when `distance <= Threshold`. Both `from` and `distance` change every frame — hence the mutable state in `StatefulInterpolation`.

### 3. SmoothDamp (direct extension of Interpolation)

Maintains its own `currentValue` and `currentVelocity` fields and calls the appropriate Unity `SmoothDamp` API each step. Does **not** extend `StatefulInterpolation` because the velocity state does not fit the from/to model. Completes when the distance/magnitude between `currentValue` and `target` falls below `Threshold`.

### Integer variants

`int` interpolations reuse the same three families but round the result to the nearest integer via `Mathf.RoundToInt` each step. `IntLerpInterpolation` extends `TimeInterpolation`. `IntMoveTowardsInterpolation` and `IntSmoothDampInterpolation` extend `Interpolation` directly and keep a private float accumulator, so sub-unit progress is preserved across frames instead of being lost to rounding.

---

## Execution Flow (per frame)

```
MonoBehaviour.Update()
  └── Interpolator.Update(Time.deltaTime)
        ├── for each interpolation in a copy of deltaTimeInterpolations (reverse):
        │     ├── if a callback removed it → skip
        │     └── interpolation.Interpolate(deltaTime)
        │           ├── if IsPaused or IsCompleted → skip
        │           ├── Evaluate(deltaTime)          ← subclass computes value
        │           └── OnInterpolation?.Invoke(value)
        └── for each completed interpolation:
              ├── remove it from the active collections
              └── interpolation.Complete()
                    ├── OnInterpolation?.Invoke(FinalValue)
                    └── OnComplete?.Invoke()
```

Each step iterates a **copy** of the list in reverse, and completed interpolations are removed once it ends, so callbacks may add or remove interpolations. One removed by a callback is not advanced or completed. Note that `OnComplete` is fired by `Complete()` **after** the interpolation has already been removed from the active collections, never from inside `Interpolate`.

---

## Design Decisions

### Why key-based?

A string key gives callers a stable, inspectable handle to an interpolation without holding a reference to the internal object. Keys can be composed at runtime (`"health-bar"`, `$"enemy-{id}-position"`) and safely passed across systems without coupling to the interpolation hierarchy.

### Why auto-remove on completion?

Completed interpolations have no further value and would waste a list iteration every frame. Auto-removal keeps the active-set minimal with zero caller ceremony — no manual cleanup needed in the happy path.

### Why is IInterpolation internal?

`IInterpolation` is an implementation detail of the `Interpolator`'s internal bookkeeping. Exposing it publicly would widen the API surface without benefit: callers never interact with interpolations directly after registration — they use the `Interpolator`'s key-based methods.

### Why not MonoBehaviour?

Keeping `Interpolator` as a pure class makes it testable, composable, and lifecycle-agnostic. A single `MonoBehaviour` wrapper in the consuming project can drive it from whatever loop is appropriate for that context.
