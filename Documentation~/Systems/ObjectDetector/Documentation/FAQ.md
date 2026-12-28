# FAQ

## Q: What is the difference between the detection strategies?

- **`ObjectPositionStrategy`** detects everything within range, filtered by a horizontal (XZ) and vertical (Y) distance — a proximity sensor.
- **`ObjectOrientationStrategy`** adds a horizontal field of view on top of the distance rule, so only objects the target is *facing* are detected — a cone of vision.
- **`CursorStrategy`** detects the object under the cursor by casting a ray from the camera — a pointer/pick sensor.
- **`CameraStrategy`** detects the objects hit by a ray cast from the camera through the center of the viewport — a crosshair/look-at sensor.

---

## Q: When are OnDetected and OnLostDetection called?

Exactly once per transition. `OnDetected` fires the update an object first enters the set; `OnLostDetection` fires the update it leaves. An object that stays detected across many updates receives neither again until it leaves and re-enters. An object destroyed while detected leaves the set without `OnLostDetection`.

---

## Q: What happens if an object sets CanBeDetected to false while detected?

On the next `UpdateDetection`, the strategy will no longer include it in the result, so the detector treats it as lost and calls `OnLostDetection`. Re-enabling `CanBeDetected` later lets it be detected again, firing `OnDetected`.

---

## Q: Does DetectedObjects allocate when I read it?

No. It returns a cached read-only view backed by an internal list that is kept in sync as objects are added and removed. Iterate it with a `for` loop: a `foreach` over an `IReadOnlyList<T>` allocates its enumerator.

---

## Q: Is the detection loop allocation-free?

Yes. The detector reuses its internal collections, the strategies reuse their result buffers, and the physics queries use `OverlapSphereNonAlloc` / `RaycastNonAlloc` into a fixed-size array. No LINQ is used in the hot path.

---

## Q: How many colliders can a strategy detect at once?

With `singleHit`, which is the default, `CursorStrategy` and `CameraStrategy` only check the first collider that the ray hits. In the other cases, each strategy uses a fixed buffer of `MAX_HITS` (20). Any hits beyond that in a single query are ignored by the underlying non-allocating physics call. Fork the strategy and raise the constant if your scene needs a larger cap.

---

## Q: What time source should I call UpdateDetection with?

`UpdateDetection` takes no time argument — it simply re-evaluates the current world state. Call it as often as you need fresh results: every `Update`, on a slower timer to save cost, or on demand right before you read `DetectedObjects`.

---

## Q: Why does CursorStrategy depend on ICursor instead of reading the mouse directly?

To stay decoupled from any specific input source. By depending on the `ICursor` abstraction, the same strategy works with the New Input System, a UI pointer, a gamepad-driven reticle, or a virtual joystick — you just implement `Position`.

---

## Q: Can I write my own detection strategy?

Yes. Implement `IDetectionStrategy.DetectObjects<T>()`, run your own query, and return the matching components. To stay allocation-free, reuse a buffer instead of returning a freshly allocated list on every call, exactly like the built-in strategies do.

---

## Q: What does SetDetectedObjects do that UpdateDetection doesn't?

`SetDetectedObjects` reconciles the set against a collection *you* supply instead of the strategy result, while firing the same enter/leave callbacks. It is handy for scripted sequences, cutscenes, or unit tests where you want deterministic control over what counts as detected.

---

## Q: Why are ObjectDetector and the strategies not MonoBehaviours?

Keeping them as pure classes makes them testable, composable, and independent of the Unity lifecycle. A single `MonoBehaviour` in your project owns the detector and drives it from whatever loop fits your architecture.
