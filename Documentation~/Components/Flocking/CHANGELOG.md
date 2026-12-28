# Changelog

All notable changes to the **Flocking** module will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] - 2026-12-31

### Added

- `FlockingHive` MonoBehaviour that instantiates, owns and drives a swarm of agents.
- Spatial grid partitioning (`Dictionary<Vector3Int, List<FlockingAgent>>`) with cell lists recycled through an internal pool to avoid per-frame allocations.
- Batched direction recalculation via a coroutine, spreading the cost of `maxAgentPerBatch` agents per frame.
- `QueryNeighbors` — cell-based neighbor lookup within a configurable radius.
- Configurable spawn batches through the `HiveAgents` struct (agent prefab pool + count), with random prefab selection per instance.
- Optional leader target that agents steer towards according to a per-agent leader influence.
- `FlockingAgent` abstract base handling movement, rotation, neighbor queries and the steering primitives: alignment, cohesion, separation and leader following.
- `BoidAgent` — classic weighted alignment, cohesion and separation.
- `VisionBasedAgent` — boid behavior restricted to neighbors inside a frontal vision cone.
- `AttractionAgent` — pull towards the hive center combined with separation.
- `PerlinAgent` — Perlin-noise wandering layered over cohesion and separation, with a per-instance random offset.
- Overview and Demo sample scenes.
- XML documentation on all types and public, internal, protected and serialized members.
