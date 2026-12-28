# FAQ

## Q: Can I register two tasks with the same key?

No. `TryAddTask` returns `false` and logs an error if a key already exists in the active collections. Remove or wait for the first task to complete before re-registering the same key.

---

## Q: What happens if I forget to call Update?

The tasks will not advance. They remain in the active collections indefinitely, consuming memory, and their callbacks will never fire. Always wire up `Update` in your driving `MonoBehaviour`.

---

## Q: Does the Scheduler use coroutines or Invoke?

No. It has no `MonoBehaviour` dependency and allocates no `WaitForSeconds` or `IEnumerator` objects. Each task is a lightweight object that accumulates the delta time you feed it through `Update`. This makes the scheduler testable, poolable, and independent of Unity's coroutine lifecycle.

---

## Q: Can I change the duration of a running task?

No. The `key`, `duration`, and `callback` are captured at registration time and are immutable for the lifetime of the task. To reschedule, remove the old task with `TryRemoveTask` and register a fresh one.

---

## Q: In what order do callbacks fire when several tasks complete on the same frame?

In the order the tasks were registered, even if their durations differ. If you need them ordered by due time instead, chain them by registering the next task from the previous task's callback.

---

## Q: Is it safe to add or remove tasks from inside a callback?

Yes. Callbacks fire after the active-list iteration has finished, not during it, so calling `TryAddTask` or `TryRemoveTask` from within a callback is safe and will not corrupt the current frame's iteration. A newly added task simply starts advancing on the next `Update`. If a callback throws, it is not repeated and the remaining ones fire on the next `Update`.

---

## Q: What time source should I pass to Update?

Whatever matches your use case. `Time.deltaTime` is the common choice for gameplay timers. You can pass `Time.unscaledDeltaTime` if a task must ignore `Time.timeScale` (e.g., a UI timer that keeps running while the game is paused), or a fixed step if you drive it from `FixedUpdate`. The scheduler is agnostic — it just accumulates the value you give it.

---

## Q: Does pausing a task stop the whole Scheduler?

No. `TryPauseTask` only pauses the single task with that key; every other task keeps advancing. There is no global pause — to freeze everything, simply stop calling `Update`.
