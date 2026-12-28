# API Reference

## IController

```csharp
public interface IController
```

Controls a single `IPawn` at a time, following an Unreal-style possession model.

### Properties

| Member | Type | Description |
|---|---|---|
| `Pawn` | `IPawn` | The pawn currently under control, or `null` when nothing is possessed. |

### Methods

| Signature | Description |
|---|---|
| `bool Possess(IPawn possessable)` | Takes control of the pawn, releasing the previously possessed one first. |
| `void Unpossess()` | Releases the currently possessed pawn, if any. |

---

## IPawn

```csharp
public interface IPawn
```

A pawn that can be possessed by an `IController`. The controller invokes these callbacks in balanced pairs.

### Methods

| Signature | Description |
|---|---|
| `void OnPossessed(IController controller)` | Invoked when the pawn is taken under control by `controller`. |
| `void OnUnpossessed(IController controller)` | Invoked when the pawn is released from `controller`. |

---

## PossessionController

```csharp
public class PossessionController : IController
```

Example `IController` implementation. Possesses a single pawn at a time and notifies each pawn through `OnPossessed` / `OnUnpossessed`.

### Possess

| Signature | Description |
|---|---|
| `bool Possess(IPawn possessable)` | Possesses `possessable`, releasing the previous pawn first. |

> `Possess` returns:
> - `false` when `possessable` is `null`.
> - `true` when `possessable` is already the possessed pawn (no callbacks fire).
> - `false` when called reentrantly — from within an `OnPossessed` / `OnUnpossessed` callback — while a transition is in progress.
> - `true` otherwise, after releasing the previous pawn and possessing the new one.
>
> The callbacks must not throw. `Pawn` changes before they run, so an exception reaches the caller of `Possess` and leaves the new pawn assigned even if its `OnPossessed` never ran.

### Unpossess

| Signature | Description |
|---|---|
| `void Unpossess()` | Releases the currently possessed pawn. Does nothing when nothing is possessed, or when called reentrantly during a transition. |
