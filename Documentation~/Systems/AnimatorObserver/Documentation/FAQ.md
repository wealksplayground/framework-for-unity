# FAQ

---

### Q: Does `AnimatorObserver` replace the Animator Controller?

**No.** It is a read-only observer. It never modifies Animator parameters, triggers transitions, or alters playback in any way. Your Animator Controller continues to operate exactly as configured.

---

### Q: `OnAnimationLoopStarted` is not firing for my animation. Why?

Make sure that **Loop Time** is enabled in the clip, in the Import Settings of its model or in the Inspector of the `.anim` file. `AnimatorObserver` only detects loop iterations when `AnimatorStateInfo.loop` is `true`; for the other states it does not check `normalizedTime`.

---

### Q: Can I use `AnimatorObserver` with an Animator that has multiple layers?

Yes. Every layer is tracked independently. Both `OnAnimationStateChanged` and `OnAnimationLoopStarted` include a `layerIndex` parameter so you can distinguish events coming from different layers.

---

### Q: Is it safe to call `Update()` before `Start()`?

Yes. `Update()` checks `IsInitialized` before doing any work and exits immediately if the observer has not been initialized. There are no exceptions or side effects.

---

### Q: What happens if I assign a `null` Animator?

`Start()` validates the `Animator` reference and calls `Debug.LogError` if it is `null`, then returns early without initializing. `IsInitialized` remains `false`, so subsequent `Update()` calls are no-ops. No exception is thrown.

---

### Q: Can I have multiple `AnimatorObserver` instances for the same `Animator`?

Yes. Each instance maintains its own independent state snapshot, so multiple observers on the same `Animator` work correctly. This is useful when different systems care about different layers or event types.

---

### Q: `loopCount` is sometimes greater than 1. Is that expected?

Yes, on rare occasions (very low frame rate or a very short animation clip) more than one full cycle can elapse in a single frame. The `loopCount` parameter reports exactly how many whole cycles were completed so you can handle those cases accurately instead of silently dropping events.
