# AnimatorObserver

A lightweight observation layer for Unity's `Animator` component. `AnimatorObserver` raises C# events whenever an animation state changes or a looping state completes a new iteration — without replacing or interfering with your Animator Controller.

---

## Features

- **State change detection** — fires `OnAnimationStateChanged` when a layer enters a different animation state, once the transition to it has finished.
- **Loop iteration detection** — fires `OnAnimationLoopStarted` each time a looping animation completes a full cycle.
- **Multi-layer support** — independently tracks every layer of the target `Animator`.
- **Pure C# class** — no `MonoBehaviour` inheritance; plug it into any existing component or system.

---

## Requirements

- Unity **6000.3** or later.
- Any `Animator` component with a configured Animator Controller.

---

## Quick Start

```csharp
using UnityEngine;
using WealksPlayground.Systems.AnimatorObserver.Runtime;

public class PlayerAnimationHandler : MonoBehaviour {
    [SerializeField] private Animator animator;

    private AnimatorObserver animatorObserver;

    private void Start() {
        animatorObserver = new AnimatorObserver(animator);

        animatorObserver.OnAnimationStateChanged += HandleStateChanged;
        animatorObserver.OnAnimationLoopStarted  += HandleLoopStarted;

        animatorObserver.Start();
    }

    private void Update() {
        animatorObserver.Update();
    }

    private void HandleStateChanged(int layerIndex, AnimatorStateInfo previous, AnimatorStateInfo current) {
        Debug.Log($"Layer {layerIndex}: state changed (hash {previous.fullPathHash} → {current.fullPathHash})");
    }

    private void HandleLoopStarted(int layerIndex, AnimatorStateInfo state, int loopCount) {
        Debug.Log($"Layer {layerIndex}: {loopCount} loop(s) completed");
    }
}
```

---

## Documentation

| Document | Description |
|---|---|
| [Getting Started](Documentation/GettingStarted.md) | Step-by-step integration guide |
| [API Reference](Documentation/API.md) | Full public API |
| [Architecture](Documentation/Architecture.md) | Design decisions and internals |
| [FAQ](Documentation/FAQ.md) | Frequently asked questions |
| [Samples](Documentation/Samples.md) | What the sample scenes contain |
| [Changelog](CHANGELOG.md) | Version history |

---

## License

[MIT](LICENSE.md) © 2025 Wealk's Playground
