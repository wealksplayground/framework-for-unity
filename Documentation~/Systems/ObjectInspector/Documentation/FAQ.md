# FAQ

## Q: What happens if I forget to call Update?

The inspection will not advance. The object stays in whatever phase it was in, its transition never progresses, and the `OnInspectionFinished` event never fires. Always wire up `Update` in your driving `MonoBehaviour`.

---

## Q: Does the inspector use coroutines or Invoke?

No. It has no `MonoBehaviour` dependency and allocates no `WaitForSeconds` or `IEnumerator` objects. Each frame it just advances its transition by the delta time you feed it through `Update`. This makes the inspector testable and independent of Unity's coroutine lifecycle.

---

## Q: Why does the object return smoothly even after I rotate or zoom it?

`EndInspection` captures the object's current pose as the return origin, so the ease-out interpolates from where the object actually is toward its original pose. Without this, the object would snap back to the inspection anchor on the first frame of the return.

---

## Q: What does a transition duration of zero do?

It makes both the ease-in and the ease-out instant. The division by the duration is skipped, so the object jumps straight to the anchor when inspection starts and straight back to its original pose when it ends — with no `NaN` artefacts.

---

## Q: Why don't my rotate/zoom/pan inputs do anything?

Two things must be true: the matching `InspectNavigation` flag has to be enabled in the `InspectorConfiguration`, and the object has to be in the `Inspecting` phase. Offsets fed through `SetRotationOffset`, `SetZoomOffset`, and `SetPanOffset` during the ease-in are applied when that phase begins, and during the ease-out they have no effect. The smoothing factor of that channel must also be greater than 0, and zoom and pan need their range, because an unset one keeps the value at 0.

---

## Q: What space are the offsets applied in?

World space, starting from the inspection anchor. Rotation is accumulated in degrees around the world X and Y axes, and pan is added to the position along the world X and Y axes. Zoom is added to the local scale, the same amount on the three axes.

---

## Q: Is it safe to call EndInspection when nothing is being inspected?

Yes. `EndInspection` only acts while the inspector is in the `StartInspection` or `Inspecting` phase; otherwise it does nothing, so redundant calls are harmless.

---

## Q: What happens if the inspected object is destroyed mid-inspection?

`Update` checks for a missing object each frame. Instead of dereferencing the destroyed transform, it closes the inspection cleanly: it resets to the idle `None` state **and** raises `OnInspectionFinished`. This means that `Update` never throws because of a destroyed target, and any consumer that stows state when inspection starts — for example a possession manager that unpossesses the pawn on finish — still receives its teardown signal. `EndInspection` makes the same check, so it is safe to call it before the next `Update`.

---

## Q: What time source should I pass to Update?

Whatever matches your use case. `Time.deltaTime` is the common choice; pass `Time.unscaledDeltaTime` if the inspection must keep running while the game is paused. The inspector is agnostic — it just accumulates the value you give it.
