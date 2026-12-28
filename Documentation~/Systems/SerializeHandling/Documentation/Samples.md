# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Systems/SerializeHandling/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Systems/SerializeHandling/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`SerializeHandlingOverview` turns a `CrateData` into text and back. The data has basic types, Unity types and a list. The buttons choose between the JSON handler of the module and `UnityJsonSerializeHandler`, an example of a handler of your own, and try to read content that is not valid.

---

## Demo

A garage to design a car. `Garage` turns the design into a code that another player can paste to get the same car, and gives a notice when the code is not valid.
