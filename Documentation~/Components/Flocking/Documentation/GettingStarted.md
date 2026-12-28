# Getting Started

This guide walks you through setting up the Flocking module from scratch, from authoring an agent prefab to running a mixed swarm that follows a leader.

---

## Step 1 — Create an agent prefab

An agent is just a GameObject with one agent component (`BoidAgent`, `VisionBasedAgent`, `AttractionAgent` or `PerlinAgent`).

1. Create a GameObject with the visual you want the agent to have (a mesh, sprite or a simple primitive).
2. Add one agent component to it. For a classic flock, add **Boid Agent**.
3. Tune the shared movement fields inherited from `FlockingAgent`:
   - **Max Speed** — top speed in units per second.
   - **Acceleration** — how quickly it reaches the desired velocity.
   - **Rotation Speed** — how quickly it turns towards its heading.
   - **Neighbor Radius** — how far it looks for other agents.
   - **Leader Influence** — `0` ignores the leader, `1` follows it exclusively.
4. Tune the type-specific weights (for a `BoidAgent`: alignment, cohesion, separation strengths and separation distance).
5. Save the GameObject as a **prefab**.

> Do not place agent prefabs in the scene directly — the hive instantiates them at runtime.

---

## Step 2 — Add the hive

1. Create an empty **GameObject** in your scene (e.g., name it `Hive`). Its position is the swarm's origin and the point `AttractionAgent` is pulled towards.
2. Add the **Flocking Hive** component.
3. Configure it in the Inspector:
   - **Cell Size** — the spatial grid cell size. It must be greater than `0`, or the hive logs an error and spawns no agents. Set it close to your agents' neighbor radius for the cheapest queries.
   - **Max Agent Per Batch** — how many agents recalculate their direction each frame. Use `0` to update every agent every frame, or a smaller number to spread the cost of large swarms.
   - **Hive Agents** — add an element and:
     - assign one or more agent prefabs to **Agents** (one is chosen at random per instance),
     - set **Count** to the number of agents to spawn from this batch.
   - **Leader Target** *(optional)* — a transform the agents steer towards.

You can add several **Hive Agents** entries to mix different agent types and counts in the same swarm.

---

## Step 3 — Run it

Press **Play**. On `Awake` the hive instantiates all configured agents as its children and initializes them; while enabled it continuously rebuilds the spatial grid and recalculates directions, and each frame it moves the agents. No extra calls are required.

```csharp
// Everything is driven by the FlockingHive component — no runtime code is needed
// for a basic swarm. Just configure the Inspector and press Play.
```

---

## Step 4 — Add a leader (optional)

To make the swarm follow something:

1. Assign any moving transform (a player, a waypoint, an empty object animated by a script) to the hive's **Leader Target**.
2. On each agent prefab, raise **Leader Influence** above `0`. At `1` the agent follows the leader exclusively; values in between blend the leader direction with the flocking steering.

```csharp
// Example: move a leader target around and let the swarm chase it.
using UnityEngine;

public class LeaderMover : MonoBehaviour {
    [SerializeField]
    private float speed;
    [SerializeField]
    private float radius;

    private void Update() {
        var angle = Time.time * speed;
        transform.position = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
    }
}
```

---

## Choosing an agent type

| Agent | Behavior | Good for |
|---|---|---|
| `BoidAgent` | Alignment + cohesion + separation | General-purpose flocks: birds, fish. |
| `VisionBasedAgent` | Boid limited to a frontal vision cone | More directional, realistic sight-driven flocks. |
| `AttractionAgent` | Pull towards the hive center + separation | Swarms that orbit or cluster around a point. |
| `PerlinAgent` | Perlin-noise wandering + cohesion + separation | Organic, meandering ambient swarms. |

---

## Notes

- Keep **Cell Size** in the same ballpark as the largest **Neighbor Radius** among your agents. Much smaller cells scan many buckets; much larger cells scan too many agents per bucket.
- For large swarms, lower **Max Agent Per Batch** so direction recalculation is spread across several frames. Movement still runs every frame, so agents keep moving smoothly.
- The hive parents every agent to itself, so moving, rotating or scaling the hive also moves the agents that are already spawned. It also moves the attraction point used by `AttractionAgent`.
- See the [Samples](Samples.md) for a ready-made **Overview** scene (every feature) and a **Demo** scene (a realistic use case).
