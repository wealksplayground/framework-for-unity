# Flocking

A lightweight swarm-management module for Unity. A single `FlockingHive` spawns and drives a flock of agents, partitioning them into a spatial grid for fast neighbor queries and recalculating their steering across frames in fixed-size batches. Several agent types provide different behaviors out of the box, and new ones can be added by extending a single abstract base.

## Features

- **Hive-driven swarms** — one `FlockingHive` owns, spawns and updates every agent; no per-agent bookkeeping required.
- **Spatial grid** — agents are bucketed into grid cells so neighbor queries only inspect nearby cells instead of the whole flock.
- **Batched updates** — direction recalculation is spread across frames (`maxAgentPerBatch`) to keep large swarms affordable.
- **Steering primitives** — alignment, cohesion, separation and leader following are provided by the base agent.
- **Multiple agent types** — boid, vision-based, attraction and Perlin-noise variants, ready to mix within the same hive.
- **Leader following** — an optional target that agents steer towards according to a per-agent influence.
- **Allocation-friendly** — neighbor buffers and grid cell lists are reused through internal pools.

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 or newer |

## Installation

1. Install the framework as [its README](../../../README.md#installation) explains. It contains every module.
2. No external dependencies are required.
3. Create a hive and agent prefabs (see [Getting Started](Documentation/GettingStarted.md)).

## Quick Start

```csharp
// 1. Create an agent prefab (empty GameObject) and add a BoidAgent component.
//    Tune its speed, neighbor radius and alignment/cohesion/separation weights in the Inspector.

// 2. Create an empty GameObject in your scene and add the FlockingHive component.

// 3. In the FlockingHive Inspector:
//    - Set Cell Size to roughly the agents' neighbor radius.
//    - Set Max Agent Per Batch to spread updates across frames (0 = all at once).
//    - Add a Hive Agents entry: assign one or more agent prefabs and a Count.
//    - (Optional) Assign a Leader Target transform.

// 4. Press Play. The hive instantiates the agents and starts the flocking behavior automatically.
```

## Documentation

- [Getting Started](Documentation/GettingStarted.md) — scene setup, Inspector configuration, and usage examples.
- [API Reference](Documentation/API.md) — full type and member documentation.
- [Architecture](Documentation/Architecture.md) — design overview and class diagram.
- [Samples](Documentation/Samples.md) — what the module's samples contain.
- [FAQ](Documentation/FAQ.md) — common questions and answers.

## License

[MIT](LICENSE.md)
