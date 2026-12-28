using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Components.Flocking.Runtime.Agents;
using WealksPlayground.Components.Flocking.Runtime.POCOs;

namespace WealksPlayground.Components.Flocking.Runtime {
    /// <summary>
    /// MonoBehaviour that owns and drives a swarm of <see cref="FlockingAgent"/> instances.
    /// Instantiates agents from the configured batches, maintains a spatial grid for fast
    /// neighbor queries, and recalculates every agent's steering direction across frames in
    /// fixed-size batches to spread the cost over time.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Flocking/FlockingHive")]
    public class FlockingHive : MonoBehaviour {
        // Editor variables
        /// <summary>Radius of the hive's area of influence, used for editor visualization.</summary>
        [SerializeField]
        private float radius;
        /// <summary>Maximum number of agents whose direction is recalculated per frame. Zero processes all agents in a single frame.</summary>
        [SerializeField]
        private int maxAgentPerBatch;
        /// <summary>Edge length of each spatial grid cell used to partition agents for neighbor queries. Must be greater than zero.</summary>
        [SerializeField]
        private float cellSize = 1f;
        /// <summary>Batches describing which agent prefabs to spawn and how many of each.</summary>
        [SerializeField]
        private List<HiveAgents> hiveAgents;
        /// <summary>Optional transform that agents can steer towards according to their leader influence.</summary>
        [SerializeField]
        private Transform leaderTarget;

        // Public properties
        /// <summary>The transform agents steer towards when a leader influence is configured.</summary>
        public Transform LeaderTarget => leaderTarget;

        // Private variables
        private Dictionary<Vector3Int, List<FlockingAgent>> spatialGrid;
        private Stack<List<FlockingAgent>> listPool;
        private List<FlockingAgent> agents;
        private IEnumerator flockBehaviorCoroutine;

        #region Unity methods
        private void Awake() {
            spatialGrid = new Dictionary<Vector3Int, List<FlockingAgent>>();
            listPool = new Stack<List<FlockingAgent>>();
            agents = InstantiateAgents();
            flockBehaviorCoroutine = null;
        }

        private void OnEnable() {
            if (agents != null && agents.Count > 0) {
                flockBehaviorCoroutine = CalculateFlockBehaviorCoroutine();
                StartCoroutine(flockBehaviorCoroutine);
            }
        }

        private void OnDisable() {
            if (flockBehaviorCoroutine != null) {
                StopCoroutine(flockBehaviorCoroutine);
                flockBehaviorCoroutine = null;
            }
        }

        private void Update() {
            RemoveDestroyedAgents();
            foreach (var agent in agents)
                agent.UpdateAgent(Time.deltaTime);
        }

        private void OnDrawGizmosSelected() {
            Gizmos.DrawWireSphere(transform.position, radius);
        }
        #endregion

        #region Internal methods
        /// <summary>
        /// Fills <paramref name="buffer"/> with every agent within <paramref name="neighborRadius"/> of
        /// <paramref name="querier"/>, using the spatial grid to inspect only the surrounding cells.
        /// </summary>
        /// <param name="querier">Agent requesting its neighbors; excluded from the results.</param>
        /// <param name="neighborRadius">Search radius, in world units.</param>
        /// <param name="buffer">List that receives the neighbors. Cleared before being populated.</param>
        internal void QueryNeighbors(FlockingAgent querier, float neighborRadius, List<FlockingAgent> buffer) {
            buffer.Clear();

            var queryPosition = querier.transform.position;
            var center = WorldToCell(queryPosition);
            var cellSpan = Mathf.CeilToInt(neighborRadius / cellSize);
            var radiusSq = neighborRadius * neighborRadius;
            for (var x = -cellSpan; x <= cellSpan; x++)
                for (var y = -cellSpan; y <= cellSpan; y++)
                    for (var z = -cellSpan; z <= cellSpan; z++)
                        if (spatialGrid.TryGetValue(center + new Vector3Int(x, y, z), out var cell))
                            foreach (var agent in cell)
                                if (agent != querier && (agent.transform.position - queryPosition).sqrMagnitude <= radiusSq)
                                    buffer.Add(agent);
        }
        #endregion

        #region Private methods
        /// <summary>
        /// Coroutine that continuously rebuilds the spatial grid and recalculates agent directions
        /// in batches of <see cref="maxAgentPerBatch"/>, yielding between batches to spread the load.
        /// </summary>
        private IEnumerator CalculateFlockBehaviorCoroutine() {
            while (true) {
                RebuildSpatialGrid();

                var batchSize = maxAgentPerBatch > 0 ? maxAgentPerBatch : agents.Count;
                var processed = 0;
                for (var i = 0; i < agents.Count; i++) {
                    agents[i].RecalculateDirection();
                    processed++;

                    if (processed >= batchSize) {
                        processed = 0;
                        yield return null;
                    }
                }

                // Without agents left there is no batch to wait for, and the loop would never yield.
                if (processed > 0 || agents.Count == 0) yield return null;
            }
        }

        /// <summary>
        /// Reassigns any agent that has moved into a different grid cell, recycling emptied cell lists
        /// through the internal pool to avoid per-frame allocations.
        /// </summary>
        private void RebuildSpatialGrid() {
            RemoveDestroyedAgents();
            foreach (var agent in agents) {
                var newCell = WorldToCell(agent.transform.position);
                if (newCell != agent.CurrentCell) {
                    RemoveFromCell(agent);
                    if (!spatialGrid.TryGetValue(newCell, out var newList)) {
                        newList = listPool.Count > 0 ? listPool.Pop() : new List<FlockingAgent>();
                        spatialGrid[newCell] = newList;
                    }

                    newList.Add(agent);
                    agent.SetCurrentCell(newCell);
                }
            }
        }

        /// <summary>Drops the agents destroyed by other code from the hive and from the spatial grid.</summary>
        private void RemoveDestroyedAgents() {
            for (var i = agents.Count - 1; i >= 0; --i)
                if (agents[i] == null) {
                    RemoveFromCell(agents[i]);
                    agents.RemoveAt(i);
                }
        }

        /// <summary>Takes an agent out of its current grid cell, recycling the cell list when it is left empty.</summary>
        /// <param name="agent">Agent to take out. It can be destroyed, because only its cell coordinate is read.</param>
        private void RemoveFromCell(FlockingAgent agent) {
            if (agent.CurrentCell.x != int.MinValue && spatialGrid.TryGetValue(agent.CurrentCell, out var cell)) {
                cell.Remove(agent);
                if (cell.Count == 0) {
                    listPool.Push(cell);
                    spatialGrid.Remove(agent.CurrentCell);
                }
            }
        }
        #endregion

        #region Auxiliar functions
        /// <summary>
        /// Instantiates every configured batch, parents each agent to the hive and initializes it.
        /// Entries without agent prefabs are skipped with a warning, and nothing is spawned without a valid cell size.
        /// </summary>
        /// <returns>The instantiated agents.</returns>
        private List<FlockingAgent> InstantiateAgents() {
            var agents = new List<FlockingAgent>();
            if (cellSize <= 0f) {
                Debug.LogError($"{nameof(FlockingHive)}: Cell Size must be greater than zero, so no agents are spawned.", this);
                return agents;
            }

            foreach (var hiveAgent in hiveAgents) {
                if ((hiveAgent.Agents == null || hiveAgent.Agents.Count == 0) && hiveAgent.Count > 0) {
                    Debug.LogWarning($"{nameof(FlockingHive)}: skipping a hive entry with Count {hiveAgent.Count} because it has no agent prefabs assigned.", this);
                    continue;
                }

                for (var i = 0; i < hiveAgent.Count; i++) {
                    var agentPrefab = hiveAgent.Agents[Random.Range(0, hiveAgent.Agents.Count)];
                    var agentInstance = Instantiate(agentPrefab, transform);
                    agentInstance.Initialize(this);
                    agents.Add(agentInstance);
                }
            }

            return agents;
        }

        /// <summary>Converts a world position into its integer spatial grid cell coordinate.</summary>
        /// <param name="position">World-space position to convert.</param>
        /// <returns>The grid cell that contains <paramref name="position"/>.</returns>
        private Vector3Int WorldToCell(Vector3 position) {
            return new Vector3Int(Mathf.FloorToInt(position.x / cellSize), Mathf.FloorToInt(position.y / cellSize), Mathf.FloorToInt(position.z / cellSize));
        }
        #endregion
    }
}
