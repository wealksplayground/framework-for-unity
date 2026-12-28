# Getting Started

This guide walks you through integrating `AnimatorObserver` into a Unity project from scratch.

---

## Step 1 — Create the instance

`AnimatorObserver` is a plain C# class. Instantiate it inside the `MonoBehaviour` that owns the `Animator`, passing the component as the only constructor argument.

```csharp
[SerializeField] private Animator animator;

private AnimatorObserver animatorObserver;

private void Awake() {
    animatorObserver = new AnimatorObserver(animator);
}
```

---

## Step 2 — Subscribe to events

Subscribe to `OnAnimationStateChanged` and/or `OnAnimationLoopStarted` before calling `Start()`.

```csharp
private void Awake() {
    animatorObserver = new AnimatorObserver(animator);

    animatorObserver.OnAnimationStateChanged += HandleStateChanged;
    animatorObserver.OnAnimationLoopStarted  += HandleLoopStarted;
}

private void HandleStateChanged(int layerIndex, AnimatorStateInfo previous, AnimatorStateInfo current) {
    // Called whenever the active state on 'layerIndex' changes.
}

private void HandleLoopStarted(int layerIndex, AnimatorStateInfo state, int loopCount) {
    // Called each time a looping state completes a full cycle on 'layerIndex'.
}
```

Remember to unsubscribe when the `MonoBehaviour` is destroyed to avoid memory leaks.

```csharp
private void OnDestroy() {
    animatorObserver.OnAnimationStateChanged -= HandleStateChanged;
    animatorObserver.OnAnimationLoopStarted  -= HandleLoopStarted;
}
```

---

## Step 3 — Call Start() and Update()

Forward the Unity lifecycle to the observer.

```csharp
private void Start() {
    animatorObserver.Start(); // captures the initial state snapshot
}

private void Update() {
    animatorObserver.Update(); // detects changes and raises events
}
```

`Start()` must be called before the first `Update()`. Calling `Update()` before `Start()` is safe — it is silently ignored.

---

## Complete Example

```csharp
using UnityEngine;
using WealksPlayground.Systems.AnimatorObserver.Runtime;

public class PlayerAnimationHandler : MonoBehaviour {
    [SerializeField] private Animator animator;

    private AnimatorObserver animatorObserver;

    private void Awake() {
        animatorObserver = new AnimatorObserver(animator);

        animatorObserver.OnAnimationStateChanged += HandleStateChanged;
        animatorObserver.OnAnimationLoopStarted  += HandleLoopStarted;
    }

    private void Start() {
        animatorObserver.Start();
    }

    private void Update() {
        animatorObserver.Update();
    }

    private void OnDestroy() {
        animatorObserver.OnAnimationStateChanged -= HandleStateChanged;
        animatorObserver.OnAnimationLoopStarted  -= HandleLoopStarted;
    }

    private void HandleStateChanged(int layerIndex, AnimatorStateInfo previous, AnimatorStateInfo current) {
        Debug.Log($"[Layer {layerIndex}] State changed: {previous.fullPathHash} → {current.fullPathHash}");
    }

    private void HandleLoopStarted(int layerIndex, AnimatorStateInfo state, int loopCount) {
        Debug.Log($"[Layer {layerIndex}] Loop completed × {loopCount}");
    }
}
```
