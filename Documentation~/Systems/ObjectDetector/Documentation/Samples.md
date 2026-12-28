# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/ObjectDetector/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/ObjectDetector/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`ObjectDetectorOverview` uses one detector with `CameraStrategy`, `CursorStrategy`, `ObjectOrientationStrategy` and `ObjectPositionStrategy`. The detected objects turn red. The buttons also change between one and several detections, disable half of the objects, stop the updates and force or clear the detection. The active strategy has the red button, and the single hit option is disabled with the strategies that do not have it. Turn with A and D.

---

## Demo

A sentry turret. `SentryTurret` sweeps the area with `ObjectOrientationStrategy` until a `PatrolDrone` enters its field of view, and then follows the nearest one. There is nothing to press.
