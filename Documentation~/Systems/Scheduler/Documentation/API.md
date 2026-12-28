# API Reference

## Scheduler

```csharp
public class Scheduler
```

The main entry point. Manages all active timer tasks.

### Constructor

| Signature | Description |
|---|---|
| `Scheduler()` | Initializes the internal collections. |

### Update loop driver

| Method | Description |
|---|---|
| `void Update(float deltaTime)` | Advances all active tasks; removes completed ones and fires their callbacks in registration order. |

### TryAddTask

| Signature | Description |
|---|---|
| `bool TryAddTask(string key, float duration, Action callback)` | Registers a task that fires `callback` after `duration` seconds. |

> `TryAddTask` returns `false` (and logs an error) when:
> - `key` is null or whitespace.
> - `duration` is less than or equal to zero.
> - A task with the same key already exists.

### Lifecycle

| Method | Description |
|---|---|
| `bool TryPauseTask(string key)` | Pauses the task so it stops accumulating time. Returns false if not found. |
| `bool TryResumeTask(string key)` | Resumes the task so it continues accumulating time. Returns false if not found. |
| `bool TryRemoveTask(string key)` | Removes the task without firing its callback. Returns false if not found. |

> The three methods also log an error when the key is not found.

---

## ScheduleTask

```csharp
internal class ScheduleTask
```

Internal timer instance managed by the `Scheduler`. Not part of the public API — callers interact with tasks exclusively through the `Scheduler`'s key-based methods.

| Member | Type | Description |
|---|---|---|
| `Key` | `string` | Unique identifier used to register and look up the task. |
| `IsPaused` | `bool` | True while the task skips time accumulation. |
| `IsCompleted` | `bool` | True once accumulated time reaches the duration. |
| `Callback` | `Action` | Action invoked once when the task completes. |
| `Update(float deltaTime)` | `void` | Accumulates delta time while not paused or completed. |
| `Pause()` | `void` | Suspends time accumulation. |
| `Resume()` | `void` | Resumes time accumulation. |
