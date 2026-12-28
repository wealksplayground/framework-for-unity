# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/Scheduler/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/Scheduler/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`SchedulerOverview` adds, pauses, resumes and removes three tasks with different durations, and each `TaskBell` rings when its task finishes. It also changes the time that the scheduler receives.

---

## Demo

A farm. Each `FarmPlot` adds the task of its crop to the scheduler of `Farm`, without its own `Update` or coroutines. Click a plot to plant it and click it again to harvest it.
