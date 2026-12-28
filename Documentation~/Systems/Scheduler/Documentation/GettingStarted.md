# Getting Started

This guide walks through every step needed to use the Scheduler system in a Unity project.

---

## Step 1 — Create the Scheduler

`Scheduler` is a plain C# class. Create one instance wherever it makes sense for your architecture — typically in the `Awake` method of a controlling `MonoBehaviour`.

```csharp
private Scheduler scheduler;

private void Awake() {
    scheduler = new Scheduler();
}
```

---

## Step 2 — Drive it from Update

The `Scheduler` has no internal clock. You must forward a delta time each frame. In Unity this is `Time.deltaTime`, but any time source works.

```csharp
private void Update() {
    scheduler.Update(Time.deltaTime);
}
```

---

## Step 3 — Register a task

A task fires its callback once, after the given duration elapses.

```csharp
bool added = scheduler.TryAddTask(
    key: "respawn",
    duration: 3f,
    callback: () => RespawnPlayer()
);
```

`TryAddTask` returns `false` and logs an error if the key is null or whitespace, the duration is not greater than zero, or a task with the same key already exists.

### Example: chaining tasks

Because a callback runs safely after the frame's iteration, it can register the next task in a sequence:

```csharp
scheduler.TryAddTask("phase-1", 2f, () => {
    StartPhaseTwo();
    scheduler.TryAddTask("phase-2", 5f, EndBattle);
});
```

---

## Step 4 — Pause and Resume

Pausing suspends time accumulation without removing the task or losing its progress.

```csharp
scheduler.TryPauseTask("respawn");

// ... later ...

scheduler.TryResumeTask("respawn");
```

Both methods return `false` and log an error if the key is not found.

---

## Step 5 — Remove manually

Completed tasks are removed automatically. To cancel a task early — without firing its callback:

```csharp
scheduler.TryRemoveTask("respawn");
```

---

## Step 6 — Composing keys

Keys are plain strings, so you can build them from runtime data to track many tasks at once:

```csharp
foreach (var enemy in enemies)
    scheduler.TryAddTask($"enemy-{enemy.Id}-cooldown", enemy.CooldownSeconds, () => enemy.ReadyToAttack());
```

Just make sure every active key is unique — registering a duplicate key fails until the first task completes or is removed.
