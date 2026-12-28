# FAQ

---

## Do I need to write any code to use the module?

No. A basic swarm is fully configured through the `FlockingHive` Inspector: set the cell size, add a spawn batch with agent prefabs and a count, and press Play. Code is only needed if you want to move a custom leader target or author a new agent type.

---

## Why aren't my agents finding any neighbors?

Check these values, which are `0` until you set them:

- **Neighbor Radius** of the agent: other agents farther than this distance are not neighbors.
- **Vision Angle** of a `VisionBasedAgent`: agents outside the cone are discarded.

Any **Cell Size** greater than `0` finds the same neighbors; it only changes the cost. The query scans `ceil(neighborRadius / cellSize)` cells in each direction around the agent, so keep **Cell Size** roughly equal to the largest neighbor radius among your agents.

---

## Can I destroy an agent while the hive is running?

Yes. Call `Destroy` on its GameObject: the hive drops it before the next step and the other agents no longer count it as a neighbor. The hive does not spawn a replacement.

---

## Should I put agent prefabs in the scene?

No. The hive instantiates every agent at runtime from its **Hive Agents** batches and parents them to itself. Placing agent prefabs directly in the scene would create agents that are never initialized by a hive and therefore never update.

---

## Can I mix different agent types in one hive?

Yes. Add multiple **Hive Agents** entries, each with its own prefab pool and count. You can also assign several prefabs to a single entry — one is chosen at random for each spawned instance, which is handy for visual variety.

---

## What does `Max Agent Per Batch` do?

It caps how many agents recalculate their steering direction per frame. With `0`, every agent is recalculated every frame. With a smaller value, the work is spread across several frames, which keeps large swarms affordable. Movement, position and rotation still update every frame for every agent, so the swarm keeps moving smoothly regardless of the batch size.

---

## How do I make the swarm follow a target?

Assign a transform to the hive's **Leader Target**, then raise **Leader Influence** above `0` on the agent prefabs. `1` follows the leader exclusively; intermediate values blend the leader direction with the normal flocking steering.

---

## What is the difference between `AttractionAgent` and using a leader?

`AttractionAgent` is always pulled towards the **hive's own position** (its `transform`), combined with separation — it produces a swarm that clusters around the hive origin. A leader target is a **separate transform** that any agent type can follow according to its leader influence. Use attraction to orbit a fixed point, and a leader to chase a moving one.

---

## Why does each `PerlinAgent` wander differently even with identical settings?

Each `PerlinAgent` picks a random noise offset in `Awake`. That offset shifts where the agent samples the shared Perlin field, so agents with the same tuning still follow independent, non-synchronized paths.

---

## Can I create my own agent type?

Yes. Extend `FlockingAgent` and implement `RecalculateDirection`. Inside it, call the protected steering primitives (`GetNeighbors`, `CalculateAlignment`, `CalculateCohesion`, `CalculateSeparation`, `CalculateLeaderForce`), combine them however you like, and pass the result to `ApplyDirection`. Because the agent hierarchy is `internal`, new types are added inside the module.

---

## Is the module allocation-free at runtime?

Steady-state movement avoids per-frame allocations: neighbor buffers are reused per agent and spatial-grid cell lists are recycled through an internal pool. Allocations happen up front when the hive instantiates its agents in `Awake`.

---

## Is the module thread-safe?

No. `FlockingHive` and the agents rely on Unity APIs (`Transform`, `Time`, `Instantiate`) and are meant to run on the Unity main thread only. Do not call their members from background threads.
