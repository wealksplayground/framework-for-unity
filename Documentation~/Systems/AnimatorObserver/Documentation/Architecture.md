# Architecture

## Overview

`AnimatorObserver` is a **pure observation wrapper** around Unity's `Animator` component. It does not drive, override, or replace the Animator Controller — it merely reads the controller's output each frame and raises events when something meaningful changes.

```
┌──────────────────────────────────────────┐
│            MonoBehaviour (owner)         │
│  ┌────────────────────────────────────┐  │
│  │       AnimatorObserver         │  │
│  │  · Start()                         │  │
│  │  · Update()                        │  │
│  │  · OnAnimationStateChanged (event) │  │
│  │  · OnAnimationLoopStarted  (event) │  │
│  └──────────────┬─────────────────────┘  │
│                 │ reads                  │
│          ┌──────▼──────┐                 │
│          │   Animator  │                 │
│          └─────────────┘                 │
└──────────────────────────────────────────┘
```

The owning `MonoBehaviour` is responsible for forwarding `Start()` and `Update()` calls and for subscribing to the events.

---

## Class Diagram (Mermaid)

```mermaid
classDiagram
    class AnimatorObserver {
        +event OnAnimationStateChanged
        +event OnAnimationLoopStarted
        +bool IsInitialized
        +AnimatorObserver(Animator)
        +Start()
        +Update()
        -InitializeStates()
        -CheckState(int, AnimatorStateInfo, AnimatorStateInfo)
        -Animator animator
        -AnimatorStateInfo[] states
        -int layerCount
        -bool isInitialized
    }

    AnimatorObserver --> Animator : observes
```

---

## How Detection Works

Every call to `Update()` iterates over all Animator layers. For each layer it:

1. Reads `animator.GetCurrentAnimatorStateInfo(layerIndex)` — the **current frame snapshot**.
2. Compares it against `states[layerIndex]` — the **previous frame snapshot**.
3. Decides which event (if any) to raise.
4. Stores the current snapshot into `states[layerIndex]` for the next frame.

This "previous vs current" snapshot pattern is intentionally simple: it imposes no per-state configuration and works transparently with any Animator Controller topology.

---

## State Change Detection

```
previousState.fullPathHash  ≠  currentState.fullPathHash
    └─▶ OnAnimationStateChanged(layerIndex, previousState, currentState)
```

The `fullPathHash` uniquely identifies a state within an Animator layer. When it changes between two consecutive frames, the layer has entered another state. The observer reads `GetCurrentAnimatorStateInfo`, which returns the previous state until the transition ends.

---

## Loop Iteration Detection

```
same fullPathHash  AND  currentState.loop == true
    previousLoop = floor(previousState.normalizedTime)
    currentLoop  = floor(currentState.normalizedTime)
    currentLoop > previousLoop
        └─▶ OnAnimationLoopStarted(layerIndex, currentState, currentLoop - previousLoop)
```

`normalizedTime` increases monotonically while a looping state plays (1.0 = one complete cycle, 2.0 = two complete cycles, …). Comparing the floored values of consecutive frames detects each whole-cycle crossing. The difference `currentLoop - previousLoop` accounts for frames where more than one cycle elapsed (e.g., extremely low frame rate or very short animations).

---

## Design Decisions

### Why not inherit from `MonoBehaviour`?

A `MonoBehaviour` carries lifecycle coupling, Inspector serialization overhead, and `GameObject` attachment requirements. Keeping `AnimatorObserver` as a plain C# class makes it:

- **Testable** without a Unity scene context.
- **Composable** — multiple observers can coexist in a single component.
- **Portable** — usable in editor tools, async workflows, or non-GameObject contexts.

The owner provides the Unity lifecycle; `AnimatorObserver` is only concerned with state observation logic.

### Why a per-frame snapshot instead of Animator callbacks?

Unity's `StateMachineBehaviour` callbacks run inside the Animator evaluation, which can complicate ordering relative to gameplay code. The snapshot approach:

- Guarantees events fire in a predictable, controllable moment (when `Update()` is called).
- Requires no modifications to the Animator Controller asset.
- Supports any controller topology without custom `StateMachineBehaviour` scripts on every state.
