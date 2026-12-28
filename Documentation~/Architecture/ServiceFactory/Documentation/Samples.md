# Samples

| Scene | Location |
|---|---|
| Overview | `Samples/Architecture/ServiceFactory/Overview/Scenes/SC_Overview.unity` |
| Demo | `Samples/Architecture/ServiceFactory/Demo/Scenes/SC_Demo.unity` |

They belong to the framework's single samples assembly, `WealksPlayground.Framework.Samples`. The [README of the samples](../../../../Samples~/README.md) lists what they need to run.

---

## Overview

`ServiceFactoryOverview` registers, resolves and unregisters two services: `ILampService`, implemented by two objects of the scene, and `ICounterService`, implemented by a plain class. It shows what happens when a second lamp is registered with the same interface, and when a service that is not there is requested.

---

## Demo

A vending machine. `CoinPickup`, `VendingMachine` and `WalletDisplay` ask the factory for `IWalletService` and none of them knows `WalletService`, which could be replaced with another one. Click the coins to collect them and the machine to buy a can.
