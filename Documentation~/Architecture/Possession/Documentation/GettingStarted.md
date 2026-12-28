# Getting Started

This guide walks through every step needed to use the Possession system in a Unity project.

---

## Step 1 — Make a pawn possessable

Implement `IPawn` on any component you want a controller to be able to take over. The two callbacks are invoked by the controller as it takes and releases control.

```csharp
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;
using UnityEngine;

public class Pawn : MonoBehaviour, IPawn {
    public void OnPossessed(IController controller) {
        // Enable input, camera, HUD, etc.
    }

    public void OnUnpossessed(IController controller) {
        // Disable input, release camera, etc.
    }
}
```

---

## Step 2 — Create the controller

`PossessionController` is a plain C# class. Create one instance wherever it makes sense for your architecture — typically in the `Awake` of a controlling `MonoBehaviour`.

```csharp
private PossessionController controller;

private void Awake() {
    controller = new PossessionController();
}
```

---

## Step 3 — Possess a pawn

`Possess` takes control of a pawn and fires its `OnPossessed`. If the controller already held another pawn, that pawn is released first through its `OnUnpossessed`.

```csharp
bool possessed = controller.Possess(pawn);
```

`Possess` returns `false` when the pawn is `null` or when the call is made reentrantly from within a callback. Possessing the pawn already under control returns `true` without firing any callback.

---

## Step 4 — Switch pawns

Possessing a new pawn releases the previous one automatically — you do not need to unpossess first.

```csharp
controller.Possess(firstPawn);   // firstPawn.OnPossessed
controller.Possess(secondPawn);  // firstPawn.OnUnpossessed, then secondPawn.OnPossessed
```

---

## Step 5 — Release control

`Unpossess` releases the currently possessed pawn, firing its `OnUnpossessed`. It does nothing when the controller possesses nothing.

```csharp
controller.Unpossess();          // secondPawn.OnUnpossessed
```

---

## Step 6 — Read the current pawn

`Pawn` exposes the pawn currently under control, or `null` when nothing is possessed.

```csharp
if (controller.Pawn != null)
    Debug.Log("Controlling a pawn.");
```

> Changing possession from inside `OnPossessed` or `OnUnpossessed` is rejected while the transition is running (`Possess` returns `false`, `Unpossess` is ignored). If you need to react to a possession event by switching pawns, defer the call to the next frame.
