# Architecture

## Overview

`Scheduler` is a **pure C# class** — no `MonoBehaviour`, no `ScriptableObject`. It owns three internal collections and must be driven manually from a `MonoBehaviour` by calling `Update(Time.deltaTime)` each frame.

Every task is identified by a **unique string key**. The `Scheduler` stores it in a `Dictionary<string, ScheduleTask>` for O(1) lookup, and in a `List<ScheduleTask>` for frame-ordered evaluation — a double index over the same instances.

---

## Class Structure

```mermaid
classDiagram
    direction TB

    class Scheduler {
        -Dictionary~string, ScheduleTask~ taskDictionary
        -List~ScheduleTask~ tasks
        -List~ScheduleTask~ completedTasks
        +Update(float deltaTime)
        +TryAddTask(string key, float duration, Action callback) bool
        +TryPauseTask(string key) bool
        +TryResumeTask(string key) bool
        +TryRemoveTask(string key) bool
    }

    class ScheduleTask {
        <<internal>>
        +string Key
        +bool IsPaused
        +bool IsCompleted
        +Action Callback
        -float duration
        -float elapsedTime
        -bool isPaused
        +Update(float deltaTime)
        +Pause()
        +Resume()
    }

    Scheduler o-- ScheduleTask : owns
```

---

## The Double Index

The `Scheduler` keeps the same `ScheduleTask` instances in two structures at once:

- **`taskDictionary`** — a `Dictionary<string, ScheduleTask>` used for key-based operations (`TryAddTask` duplicate checks, `TryPauseTask`, `TryResumeTask`, `TryRemoveTask`). Lookups are O(1).
- **`tasks`** — a `List<ScheduleTask>` iterated every frame to advance each timer in a deterministic order.

A third list, **`completedTasks`**, is a per-frame scratch buffer. Tasks that finish during a frame are moved into it and their callbacks are fired only **after** the main iteration completes.

---

## ScheduleTask

`ScheduleTask` is an **internal** timer. It stores an immutable `key`, `duration`, and `callback`, plus mutable `elapsedTime` and `isPaused` state. Each step it accumulates delta time — but only while it is neither paused nor already completed:

```csharp
public void Update(float deltaTime) {
    if (!IsPaused && !IsCompleted)
        elapsedTime += deltaTime;
}
```

`IsCompleted` is derived (`elapsedTime >= duration`), so there is no separate completion flag to keep in sync.

---

## Execution Flow (per frame)

```
MonoBehaviour.Update()
  └── Scheduler.Update(Time.deltaTime)
        ├── for each task in tasks (registration order):
        │     ├── task.Update(deltaTime)          ← accumulates elapsed time
        │     └── if task.IsCompleted:
        │           ├── tasks.RemoveAt(index)
        │           ├── taskDictionary.Remove(task.Key)
        │           └── completedTasks.Add(task)
        └── while completedTasks has tasks:
              ├── completedTasks.RemoveAt(0)
              └── task.Callback?.Invoke()          ← callbacks fire here
```

The active list is iterated **in registration order**, and callbacks fire in that same order. The index only advances when the current task stays in the list, so `RemoveAt(index)` never skips the next one.

Each task leaves `completedTasks` before its callback runs: if a callback throws, it is not repeated and the remaining ones fire on the next update.

Callbacks are deferred until after the active iteration. A callback may register a new task or remove an existing one; running it mid-loop would mutate `tasks` while it is being iterated and corrupt the indices.

---

## Design Decisions

### Why key-based?

A string key gives callers a stable, inspectable handle to a task without holding a reference to the internal object. Keys can be composed at runtime (`"respawn"`, `$"enemy-{id}-cooldown"`) and safely passed across systems without coupling to the `ScheduleTask` type.

### Why defer callbacks until after the loop?

A callback is arbitrary user code — it may call `TryAddTask` or `TryRemoveTask`. If it ran while `tasks` was being iterated, those mutations would shift list indices and corrupt the active iteration. Collecting completed tasks first and invoking their callbacks afterwards keeps the iteration safe.

### Why auto-remove on completion?

Completed tasks have no further value and would waste a list iteration every frame. Auto-removal keeps the active set minimal with zero caller ceremony — no manual cleanup needed in the happy path.

### Why is ScheduleTask internal?

`ScheduleTask` is an implementation detail of the `Scheduler`'s internal bookkeeping. Exposing it publicly would widen the API surface without benefit: callers never interact with tasks directly after registration — they use the `Scheduler`'s key-based methods.

### Why not MonoBehaviour?

Keeping `Scheduler` as a pure class makes it testable, composable, and lifecycle-agnostic. Because it has no internal clock, it does not depend on a specific loop either: a single `MonoBehaviour` wrapper in the consuming project can drive it from whatever loop is appropriate for that context.
