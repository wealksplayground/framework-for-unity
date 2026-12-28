# FAQ

## Q: Can a controller possess more than one pawn at a time?

No. A `PossessionController` holds exactly one pawn. Possessing a new pawn releases the current one first, firing its `OnUnpossessed` before the new pawn's `OnPossessed`.

---

## Q: What happens if I possess the pawn that is already possessed?

Nothing changes. `Possess` returns `true` immediately and fires no callbacks — the operation is idempotent, so calling it repeatedly is safe.

---

## Q: In what order do the callbacks fire when switching pawns?

The previous pawn is released first, then the new one is possessed: `previous.OnUnpossessed(this)` runs before `newPawn.OnPossessed(this)`. By the time either callback runs, `Pawn` already reports the new pawn.

---

## Q: Is it safe to call Possess or Unpossess from inside a callback?

The call is rejected to protect the controller's state. While a transition is running, a reentrant `Possess` returns `false` and a reentrant `Unpossess` is ignored. Allowing the reentrant change would overwrite the in-progress transition and leak the pawn being possessed. If you must switch pawns in response to a possession event, defer the call to the next frame.

---

## Q: What does Possess return?

`false` when the pawn is `null` or when the call is reentrant during a transition; `true` when the controller possesses the pawn after the call — including the idempotent case where it was already possessed.

---

## Q: Do I have to unpossess before possessing a new pawn?

No. `Possess` releases the current pawn automatically. Call `Unpossess` only when you want the controller to end up possessing nothing.

---

## Q: Why are these plain C# classes instead of MonoBehaviours?

Keeping the controller and interfaces free of `MonoBehaviour` makes them testable and lifecycle-agnostic. Pawns still implement `IPawn` on their own components, but the possession logic itself has no dependency on Unity's update loop.
