# API Reference

This document covers the public and inheritance-facing surface of the `Flocking` module. All agent types and the `HiveAgents` batch struct are `internal` to the module; the only `public` entry point is the `FlockingHive` MonoBehaviour. The steering primitives on `FlockingAgent` are documented because they form the contract used to author new agent types.

---

## `FlockingHive` class

**Namespace:** `WealksPlayground.Components.Flocking.Runtime`
**Base class:** `MonoBehaviour`

Owns and drives a swarm of agents. On `Awake` it instantiates the configured agents; while enabled it continuously rebuilds a spatial grid and recalculates every agent's direction in batches; each frame it advances all agents. Agents destroyed by other code leave the hive before the next step.

### Inspector fields

| Field | Type | Description |
|---|---|---|
| `radius` | `float` | Radius of the hive's area of influence, drawn as a wire sphere when the hive is selected in the editor. It does not affect the simulation. |
| `maxAgentPerBatch` | `int` | Maximum number of agents whose direction is recalculated per frame. `0` processes all agents in a single frame. |
| `cellSize` | `float` | Edge length of each spatial grid cell used to partition agents for neighbor queries. Must be greater than `0`; otherwise the hive logs an error and spawns no agents (default `1`). |
| `hiveAgents` | `List<HiveAgents>` | Spawn batches describing which agent prefabs to instantiate and how many of each. |
| `leaderTarget` | `Transform` | Optional transform that agents steer towards according to their leader influence. |

### Properties

#### `LeaderTarget`

```csharp
public Transform LeaderTarget { get; }
```

The transform agents steer towards when a leader influence is configured. Returns `null` when no target is assigned.

### Methods

#### `QueryNeighbors` *(internal)*

```csharp
internal void QueryNeighbors(FlockingAgent querier, float neighborRadius, List<FlockingAgent> buffer)
```

Fills `buffer` with every agent within `neighborRadius` of `querier`, inspecting only the grid cells surrounding the querier's cell.

| Parameter | Type | Description |
|---|---|---|
| `querier` | `FlockingAgent` | Agent requesting its neighbors; excluded from the results. |
| `neighborRadius` | `float` | Search radius, in world units. |
| `buffer` | `List<FlockingAgent>` | List that receives the neighbors. Cleared before being populated. |

**Notes:**
- Called by `FlockingAgent.GetNeighbors`; it is not part of the public API.
- The number of cells scanned grows with `ceil(neighborRadius / cellSize)`, so keeping `cellSize` close to the agents' neighbor radius keeps the query cheap.

---

## `FlockingAgent` class

**Namespace:** `WealksPlayground.Components.Flocking.Runtime.Agents`
**Base class:** `MonoBehaviour` — abstract, `[DisallowMultipleComponent]`

Abstract base for every agent. Handles movement, rotation and neighbor queries, and exposes the steering primitives. Concrete agents implement `RecalculateDirection` to define their behavior.

### Inspector fields

| Field | Type | Description |
|---|---|---|
| `maxSpeed` | `float` | Maximum speed the agent can reach, in world units per second. |
| `acceleration` | `float` | Rate at which the current velocity approaches the desired velocity. |
| `rotationSpeed` | `float` | Rate, per second, at which the agent slerps towards its desired heading. It is not an angular speed in degrees. |
| `neighborRadius` | `float` | Radius within which other agents are considered neighbors. |
| `leaderInfluence` | `float` (`0–1`) | Blend factor between the computed steering and the direction to the leader. |

### Properties

#### `CurrentVelocity`

```csharp
public Vector3 CurrentVelocity { get; }
```

Current velocity of the agent, in world units per second.

#### `CurrentCell`

```csharp
public Vector3Int CurrentCell { get; }
```

Spatial grid cell the agent currently belongs to.

#### `Hive` *(protected)*

```csharp
protected FlockingHive Hive { get; }
```

The hive that owns and drives this agent.

#### `LeaderTarget` *(protected)*

```csharp
protected Transform LeaderTarget { get; }
```

The hive's leader target, or `null` when no hive or leader is assigned.

### Methods driven by the hive *(internal)*

| Method | Description |
|---|---|
| `Initialize(FlockingHive hive)` | Binds the agent to its hive and resets its runtime state. Called once after instantiation. |
| `UpdateAgent(float deltaTime)` | Advances velocity, position and rotation towards the desired direction. Called every frame. |
| `SetCurrentCell(Vector3Int cell)` | Stores the grid cell assigned by the hive. |
| `RecalculateDirection()` | Abstract. Computes and applies the next desired direction. Implemented per agent type. |

### Steering primitives *(protected)*

Author new agents by combining these helpers inside `RecalculateDirection`, then passing the result to `ApplyDirection`.

#### `GetNeighbors`

```csharp
protected virtual List<FlockingAgent> GetNeighbors()
```

Queries the hive for the agents within `neighborRadius`. Returns a reused buffer. Override to filter the neighbor set (see `VisionBasedAgent`).

#### `CalculateAlignment`

```csharp
protected Vector3 CalculateAlignment(List<FlockingAgent> neighbors)
```

Returns the normalized average heading of `neighbors`, or `Vector3.zero` when empty.

#### `CalculateCohesion`

```csharp
protected Vector3 CalculateCohesion(List<FlockingAgent> neighbors)
```

Returns the normalized direction towards the neighbors' center of mass, or `Vector3.zero` when empty.

#### `CalculateSeparation`

```csharp
protected Vector3 CalculateSeparation(List<FlockingAgent> neighbors, float separationDistance)
```

Returns a normalized repulsion direction away from neighbors closer than `separationDistance`, weighted inversely by distance. Overlapping agents are pushed in a random direction. `Vector3.zero` when no neighbor is close enough.

#### `CalculateLeaderForce`

```csharp
protected Vector3 CalculateLeaderForce(Vector3 desiredDirection)
```

Blends `desiredDirection` with the direction to the leader target according to `leaderInfluence`. Returns the input unchanged when there is no leader or the influence is zero.

#### `ApplyDirection`

```csharp
protected void ApplyDirection(Vector3 direction)
```

Sets the direction the agent steers towards on the next update. `direction` is expected to be normalized.

---

## Agent types

All agent types are `internal`, extend `FlockingAgent` and override `RecalculateDirection`.

### `BoidAgent`

Classic boid. Combines weighted alignment, cohesion and separation, then applies the leader force.

| Field | Type | Description |
|---|---|---|
| `alignmentStrength` | `float` | Weight applied to the alignment steering. |
| `cohesionStrength` | `float` | Weight applied to the cohesion steering. |
| `separationStrength` | `float` | Weight applied to the separation steering. |
| `separationDistance` | `float` | Distance below which neighbors contribute to the separation force. |

### `VisionBasedAgent`

Boid restricted to neighbors inside a frontal vision cone. Overrides `GetNeighbors` to discard neighbors outside the cone before applying the same alignment/cohesion/separation blend.

| Field | Type | Description |
|---|---|---|
| `alignmentStrength` | `float` | Weight applied to the alignment steering. |
| `cohesionStrength` | `float` | Weight applied to the cohesion steering. |
| `separationStrength` | `float` | Weight applied to the separation steering. |
| `separationDistance` | `float` | Distance below which neighbors contribute to the separation force. |
| `visionAngle` | `float` (`0–360`) | Full field-of-view angle, in degrees, of the frontal vision cone. |

### `AttractionAgent`

Pull towards the hive center combined with separation from close neighbors.

| Field | Type | Description |
|---|---|---|
| `attractionStrength` | `float` | Weight of the pull towards the hive center. |
| `separationDistance` | `float` | Distance below which neighbors contribute to the separation force. |
| `separationStrength` | `float` | Weight applied to the separation steering. |

### `PerlinAgent`

Perlin-noise wandering layered over cohesion and separation. Each instance samples the noise field from a random offset assigned in `Awake`, giving every agent an independent meandering path.

| Field | Type | Description |
|---|---|---|
| `cohesionStrength` | `float` | Weight applied to the cohesion steering. |
| `separationStrength` | `float` | Weight applied to the separation steering. |
| `separationDistance` | `float` | Distance below which neighbors contribute to the separation force. |
| `perlinScale` | `float` | Spatial scale of the Perlin noise sampled for wandering. |
| `perlinStrength` | `float` | Weight of the Perlin-noise wandering direction. |
| `speedFactor` | `float` | Multiplier applied to time when advancing through the noise field. |

---

## `HiveAgents` struct

**Namespace:** `WealksPlayground.Components.Flocking.Runtime.POCOs`
**Type:** `internal [Serializable] struct`

A spawn batch consumed by `FlockingHive`.

| Field | Type | Description |
|---|---|---|
| `Agents` | `List<FlockingAgent>` | Candidate agent prefabs; one is chosen at random per spawned instance. |
| `Count` | `int` | Number of agents to instantiate from this batch. |
