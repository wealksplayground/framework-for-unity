# Getting Started

This guide walks through every step needed to load and unload scenes with SceneTransition.

---

## Step 1 — Add SceneTransition to the scene

Create a GameObject (for example, an empty object named `SceneTransition`) in your first scene and add the component through **Add Component → Wealk's Playground/Services/SceneTransition**.

The component does not persist across scenes on its own. Keep it in a persistent bootstrap, and use a single loader for the whole game: register it in `ServiceFactory` through your own `IService` if several scenes need it.

---

## Step 2 — Reference it from your code

Expose a serialized field, drag the GameObject into it, and take the loader from the component.

```csharp
using WealksPlayground.Components.SceneTransition.Runtime;
using UnityEngine;

public class MenuController : MonoBehaviour {
    [SerializeField]
    private SceneTransitionComponent sceneTransitionComponent;

    private SceneTransition sceneTransition;

    private void Awake() => sceneTransition = sceneTransitionComponent.SceneTransition;
}
```

---

## Step 3 — Load a scene without a transition

The simplest case replaces the active scene immediately, with no overlay.

```csharp
public void LoadLevel() {
    sceneTransition.LoadSceneAsync("Level01");
}
```

Make sure `"Level01"` is added to the Scene List (**File → Build Profiles**); otherwise the load fails and `OnTransitionFailed` is raised.

---

## Step 4 — Implement an ISceneTransition overlay

To cover the screen while the load runs, implement `ISceneTransition` on a MonoBehaviour that animates an overlay (here a `CanvasGroup` fade). Invoke the supplied callback once each animation ends. The overlay must survive the load, because `HideTransition` runs after the previous scene has been destroyed: `DontDestroyOnLoad` keeps it, and it needs a root GameObject.

```csharp
using System;
using System.Collections;
using UnityEngine;
using WealksPlayground.Components.SceneTransition.Runtime;

public class FadeTransition : MonoBehaviour, ISceneTransition {
    [SerializeField]
    private CanvasGroup canvasGroup;

    [SerializeField]
    private float duration = 0.5f;

    private void Awake() => DontDestroyOnLoad(gameObject);

    public void ShowTransition(Action onShowTransitionEnded) {
        StartCoroutine(Fade(0f, 1f, onShowTransitionEnded));
    }

    public void HideTransition(Action onTransitionEnded) {
        StartCoroutine(Fade(1f, 0f, onTransitionEnded));
    }

    private IEnumerator Fade(float from, float to, Action onEnded) {
        var elapsed = 0f;

        while (elapsed < duration) {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }

        canvasGroup.alpha = to;
        onEnded?.Invoke();
    }
}
```

---

## Step 5 — Load a scene with the transition

Pass the overlay as the second argument. The screen fades to fully covered, the scene loads while hidden, then the screen fades back in.

```csharp
[SerializeField]
private FadeTransition fadeTransition;

public void StartGame() {
    sceneTransition.LoadSceneAsync("Level01", fadeTransition);
}
```

While a transitioned load is running, additional `LoadSceneAsync` calls are ignored until it finishes.

---

## Step 6 — Load additively and unload

Additive loads keep the current scenes loaded and run without an overlay.

```csharp
public void OpenPauseMenu() {
    sceneTransition.LoadAdditiveSceneAsync("PauseMenu");
}

public void ClosePauseMenu() {
    sceneTransition.UnloadSceneAsync("PauseMenu");
}
```

---

## Step 7 — React to the events

Subscribe to the lifecycle events to update UI, save state, or handle errors. Subscribe in `OnEnable` and unsubscribe in `OnDisable`.

```csharp
private void OnEnable() {
    sceneTransition.OnTransitionStarted += HandleTransitionStarted;
    sceneTransition.OnSceneLoaded       += HandleSceneLoaded;
    sceneTransition.OnSceneUnloaded     += HandleSceneUnloaded;
    sceneTransition.OnTransitionEnded   += HandleTransitionEnded;
    sceneTransition.OnTransitionFailed  += HandleTransitionFailed;
}

private void OnDisable() {
    sceneTransition.OnTransitionStarted -= HandleTransitionStarted;
    sceneTransition.OnSceneLoaded       -= HandleSceneLoaded;
    sceneTransition.OnSceneUnloaded     -= HandleSceneUnloaded;
    sceneTransition.OnTransitionEnded   -= HandleTransitionEnded;
    sceneTransition.OnTransitionFailed  -= HandleTransitionFailed;
}

private void HandleTransitionStarted() => Debug.Log("Transition started");
private void HandleSceneLoaded(string sceneName) => Debug.Log($"Loaded {sceneName}");
private void HandleSceneUnloaded(string sceneName) => Debug.Log($"Unloaded {sceneName}");
private void HandleTransitionEnded() => Debug.Log("Transition ended");
private void HandleTransitionFailed(string sceneName) => Debug.LogError($"Failed: {sceneName}");
```

A successful transitioned load raises `OnTransitionStarted` → `OnSceneLoaded` → `OnTransitionEnded`. A failure raises `OnTransitionFailed` instead of `OnTransitionEnded`, after revealing the overlay. `LoadSceneAsync` destroys the objects of the previous scene before `OnSceneLoaded`, so the listener of the last two events must be on a persistent GameObject.
