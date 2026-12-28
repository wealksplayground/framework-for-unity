# Architecture

## Overview

The Flocking module follows a hive-and-agents design. A single `FlockingHive` MonoBehaviour is the orchestrator: it spawns the agents, maintains a spatial grid, answers neighbor queries and drives every agent's update loop. The agents themselves form a small inheritance hierarchy rooted at the abstract `FlockingAgent`, which centralizes movement and the steering primitives while each concrete subtype only decides *how* to combine those primitives into a desired direction.

```
┌─────────────────────────────────────────┐
│         Scene / Game Code               │
│         (leader target, prefabs)        │
└────────────────┬────────────────────────┘
                 │ configures
┌────────────────▼────────────────────────┐
│             FlockingHive                │  MonoBehaviour  (Flocking/)
│  - Spawns agents from HiveAgents        │
│  - Spatial grid + neighbor queries      │
│  - Batched direction recalculation      │
│  - Per-frame agent movement update      │
└──────────┬───────────────────┬──────────┘
           │ owns / drives      │ QueryNeighbors
┌──────────▼──────────┐  ┌──────▼──────────────────┐
│    FlockingAgent    │  │      Spatial grid        │
│  (Flocking/Agents/) │  │  Dictionary<Vector3Int,  │
│  Movement + steering│  │    List<FlockingAgent>>  │
│  primitives (base)  │  │  + pooled cell lists     │
└──────────┬──────────┘  └──────────────────────────┘
           │ extended by
   ┌───────┼───────────┬───────────────┐
   ▼       ▼           ▼               ▼
BoidAgent VisionBased AttractionAgent PerlinAgent
```

## Class Diagram

```mermaid
classDiagram
    class FlockingHive {
        +Transform LeaderTarget
        -float radius
        -int maxAgentPerBatch
        -float cellSize
        -List~HiveAgents~ hiveAgents
        -Transform leaderTarget
        -Dictionary~Vector3Int, List~ spatialGrid
        -Stack~List~ listPool
        -List~FlockingAgent~ agents
        ~QueryNeighbors(FlockingAgent, float, List) void
        -CalculateFlockBehaviorCoroutine() IEnumerator
        -RebuildSpatialGrid() void
        -RemoveDestroyedAgents() void
        -RemoveFromCell(FlockingAgent) void
        -InstantiateAgents() List~FlockingAgent~
        -WorldToCell(Vector3) Vector3Int
    }

    class FlockingAgent {
        <<abstract>>
        +Vector3 CurrentVelocity
        +Vector3Int CurrentCell
        #FlockingHive Hive
        #Transform LeaderTarget
        -float maxSpeed
        -float acceleration
        -float rotationSpeed
        -float neighborRadius
        -float leaderInfluence
        ~Initialize(FlockingHive) void
        ~UpdateAgent(float) void
        ~SetCurrentCell(Vector3Int) void
        ~RecalculateDirection()* void
        #GetNeighbors() List
        #CalculateAlignment(List) Vector3
        #CalculateCohesion(List) Vector3
        #CalculateSeparation(List, float) Vector3
        #CalculateLeaderForce(Vector3) Vector3
        #ApplyDirection(Vector3) void
    }

    class BoidAgent {
        -float alignmentStrength
        -float cohesionStrength
        -float separationStrength
        -float separationDistance
        ~RecalculateDirection() void
    }

    class VisionBasedAgent {
        -float alignmentStrength
        -float cohesionStrength
        -float separationStrength
        -float separationDistance
        -float visionAngle
        #GetNeighbors() List
        ~RecalculateDirection() void
    }

    class AttractionAgent {
        -float attractionStrength
        -float separationDistance
        -float separationStrength
        ~RecalculateDirection() void
    }

    class PerlinAgent {
        -float cohesionStrength
        -float separationStrength
        -float separationDistance
        -float perlinScale
        -float perlinStrength
        -float speedFactor
        -Vector2 perlinOffset
        ~RecalculateDirection() void
    }

    class HiveAgents {
        <<struct>>
        +List~FlockingAgent~ Agents
        +int Count
    }

    FlockingAgent <|-- BoidAgent
    FlockingAgent <|-- VisionBasedAgent
    FlockingAgent <|-- AttractionAgent
    FlockingAgent <|-- PerlinAgent
    FlockingHive o-- FlockingAgent : owns & drives
    FlockingHive ..> HiveAgents : spawns from
    FlockingAgent ..> FlockingHive : queries
```

## Class Responsibilities

| Class | Responsibility |
|---|---|
| `FlockingHive` | Unity entry point. Spawns agents, maintains the spatial grid, answers neighbor queries, batches direction recalculation, and moves agents each frame. |
| `FlockingAgent` | Abstract base. Owns movement, rotation, the neighbor buffer and the steering primitives (alignment, cohesion, separation, leader force). |
| `BoidAgent` | Weighted alignment + cohesion + separation. |
| `VisionBasedAgent` | Boid behavior limited to neighbors inside a frontal vision cone. |
| `AttractionAgent` | Pull towards the hive center plus separation. |
| `PerlinAgent` | Perlin-noise wandering plus cohesion and separation. |
| `HiveAgents` | Value type. A spawn batch: a prefab pool and a count. |

## Update Flow

```
FlockingHive
  │
  ├─ Awake
  │     ├─ new spatialGrid, listPool
  │     └─ agents = InstantiateAgents()   // Instantiate + Initialize each agent
  │
  ├─ OnEnable
  │     └─ StartCoroutine(CalculateFlockBehaviorCoroutine)
  │
  ├─ CalculateFlockBehaviorCoroutine  (loops while enabled)
  │     ├─ RebuildSpatialGrid()            // drop destroyed agents, move the rest between cells, recycle empty lists
  │     └─ foreach agent (in batches of maxAgentPerBatch)
  │           └─ agent.RecalculateDirection()
  │                 ├─ GetNeighbors()      // → hive.QueryNeighbors (grid lookup)
  │                 ├─ combine steering primitives
  │                 ├─ CalculateLeaderForce()
  │                 └─ ApplyDirection()
  │
  └─ Update  (every frame)
        ├─ RemoveDestroyedAgents()
        └─ foreach agent
              └─ agent.UpdateAgent(deltaTime)   // velocity, position, rotation
```

## Neighbor Query Flow

```
agent.GetNeighbors()
  │
  └─ hive.QueryNeighbors(agent, neighborRadius, buffer)
        ├─ center   = WorldToCell(agent.position)
        ├─ cellSpan = ceil(neighborRadius / cellSize)
        ├─ for each cell in the (2*cellSpan+1)^3 block around center
        │     └─ for each agent in that cell
        │           └─ add if within neighborRadius (squared distance)
        └─ buffer filled with neighbors (querier excluded)
```

## Design Decisions

### Hive owns the update loop

Agents do not update themselves in their own `Update`. The hive drives them, which keeps a single, predictable ordering, lets the cost be batched with `maxAgentPerBatch`, and centralizes the spatial-grid maintenance so agents never touch it directly.

### Spatial grid with pooled cell lists

Neighbor lookups are the hot path of any flocking system. Bucketing agents into a `Dictionary<Vector3Int, List<FlockingAgent>>` reduces a naive O(n²) scan to inspecting only the cells around the querier. Emptied cell lists are pushed onto a `Stack` and reused, so steady-state movement produces no per-frame allocations for the grid.

### Separated build and query phases

`RebuildSpatialGrid` moves every agent that changed cell before any direction is recalculated, so all queries in a batch see a consistent grid. Agents track their `CurrentCell` (seeded with `int.MinValue` sentinels) so the rebuild only touches agents that actually moved between cells.

### Destroyed agents are dropped, not reported

The hive looks for destroyed agents at the start of each update and of each grid rebuild, and takes them out of its list and of their cell. Any code can then destroy an agent without telling the hive, and the rebuild also covers the ones destroyed while the hive was disabled.

### Steering primitives on the base class

Alignment, cohesion, separation and leader following are identical building blocks across agent types, so they live on `FlockingAgent`. Subtypes stay tiny — they only choose which primitives to combine and with what weights inside `RecalculateDirection`. `GetNeighbors` is `virtual` so an agent like `VisionBasedAgent` can filter the neighbor set without duplicating the grid query.

### Agents are `internal`

The agent hierarchy and the `HiveAgents` batch struct are implementation details configured through the Inspector. Keeping them `internal` means the only supported integration point is the `FlockingHive` component, and new behaviors are added by extending `FlockingAgent` inside the module rather than from outside code.
