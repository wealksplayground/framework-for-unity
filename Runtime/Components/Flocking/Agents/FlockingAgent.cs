using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Components.Flocking.Runtime.Agents {
    /// <summary>
    /// Abstract base for every flocking agent. Handles shared movement, rotation and neighbor
    /// queries, and exposes the classic steering primitives (alignment, cohesion, separation and
    /// leader following) so concrete subtypes only need to implement <see cref="RecalculateDirection"/>.
    /// </summary>
    [DisallowMultipleComponent]
    internal abstract class FlockingAgent : MonoBehaviour {
        // Public properties
        /// <summary>Current velocity of the agent, in world units per second.</summary>
        public Vector3 CurrentVelocity => currentVelocity;

        /// <summary>Spatial grid cell the agent currently belongs to.</summary>
        public Vector3Int CurrentCell => currentGridCell;

        // Protected properties
        /// <summary>The hive that owns and drives this agent.</summary>
        protected FlockingHive Hive => hive;

        /// <summary>The hive's leader target, or <c>null</c> when no hive or leader is assigned.</summary>
        protected Transform LeaderTarget => hive != null ? hive.LeaderTarget : null;

        // Editor variables
        /// <summary>Maximum speed the agent can reach, in world units per second.</summary>
        [SerializeField]
        private float maxSpeed;
        /// <summary>Rate at which the current velocity approaches the desired velocity.</summary>
        [SerializeField]
        private float acceleration;
        /// <summary>Rate, per second, at which the agent slerps towards its desired heading.</summary>
        [SerializeField]
        private float rotationSpeed;
        /// <summary>Radius, in world units, within which other agents are considered neighbors.</summary>
        [SerializeField]
        private float neighborRadius;
        /// <summary>Blend factor between the computed steering and the direction to the leader (0 = ignore, 1 = follow only).</summary>
        [SerializeField, Range(0f, 1f)]
        private float leaderInfluence;

        // Private variables
        private FlockingHive hive;
        private List<FlockingAgent> neighborBuffer;
        private Vector3Int currentGridCell;
        private Vector3 currentVelocity;
        private Vector3 desiredDirection;

        #region Internal methods
        /// <summary>Binds the agent to its hive and resets its runtime state. Call once after instantiation.</summary>
        /// <param name="hive">The hive that owns this agent.</param>
        internal void Initialize(FlockingHive hive) {
            this.hive = hive;
            neighborBuffer = new List<FlockingAgent>();
            currentVelocity = Vector3.zero;
            desiredDirection = Vector3.zero;
            currentGridCell = new Vector3Int(int.MinValue, int.MinValue, int.MinValue);
        }

        /// <summary>
        /// Advances the agent towards its desired direction, updating velocity, position and rotation.
        /// Called every frame by the hive.
        /// </summary>
        /// <param name="deltaTime">Elapsed time since the last update, in seconds.</param>
        internal void UpdateAgent(float deltaTime) {
            var targetVelocity = desiredDirection * maxSpeed;
            currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, acceleration * deltaTime);

            transform.position += currentVelocity * deltaTime;

            if (desiredDirection != Vector3.zero) {
                var targetRotation = Quaternion.LookRotation(desiredDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * deltaTime);
            }
        }

        /// <summary>Stores the spatial grid cell the agent has been assigned to by the hive.</summary>
        /// <param name="cell">The new grid cell coordinate.</param>
        internal void SetCurrentCell(Vector3Int cell) {
            currentGridCell = cell;
        }

        /// <summary>
        /// Computes and applies the agent's next desired direction. Implemented by each concrete
        /// agent type to define its particular flocking behavior.
        /// </summary>
        internal abstract void RecalculateDirection();
        #endregion

        #region Protected methods
        /// <summary>Queries the hive for the agents within <see cref="neighborRadius"/> of this agent.</summary>
        /// <returns>A reused buffer containing the current neighbors.</returns>
        protected virtual List<FlockingAgent> GetNeighbors() {
            hive.QueryNeighbors(this, neighborRadius, neighborBuffer);
            return neighborBuffer;
        }

        /// <summary>Computes the alignment steering: the average heading of the neighbors.</summary>
        /// <param name="neighbors">The neighbors to consider.</param>
        /// <returns>Normalized average velocity direction, or <see cref="Vector3.zero"/> when there are no neighbors.</returns>
        protected Vector3 CalculateAlignment(List<FlockingAgent> neighbors) {
            if (neighbors.Count == 0)
                return Vector3.zero;

            var avg = Vector3.zero;
            foreach (var neighbor in neighbors)
                avg += neighbor.CurrentVelocity;

            avg /= neighbors.Count;
            return avg.normalized;
        }

        /// <summary>Computes the cohesion steering: the direction towards the neighbors' center of mass.</summary>
        /// <param name="neighbors">The neighbors to consider.</param>
        /// <returns>Normalized direction to the group center, or <see cref="Vector3.zero"/> when there are no neighbors.</returns>
        protected Vector3 CalculateCohesion(List<FlockingAgent> neighbors) {
            if (neighbors.Count == 0)
                return Vector3.zero;

            var center = Vector3.zero;
            foreach (var neighbor in neighbors)
                center += neighbor.transform.position;

            center /= neighbors.Count;
            return (center - transform.position).normalized;
        }

        /// <summary>
        /// Computes the separation steering: a repulsion force away from neighbors closer than
        /// <paramref name="separationDistance"/>, weighted inversely by distance.
        /// </summary>
        /// <param name="neighbors">The neighbors to consider.</param>
        /// <param name="separationDistance">Distance below which neighbors start pushing this agent away.</param>
        /// <returns>Normalized repulsion direction, or <see cref="Vector3.zero"/> when no neighbor is close enough.</returns>
        protected Vector3 CalculateSeparation(List<FlockingAgent> neighbors, float separationDistance) {
            if (neighbors.Count == 0)
                return Vector3.zero;

            var position = transform.position;
            var force = Vector3.zero;
            foreach (var neighbor in neighbors) {
                var diff = position - neighbor.transform.position;
                var dist = diff.magnitude;
                if (dist < separationDistance)
                    // Overlapping agents, such as freshly spawned ones, have no direction to separate along.
                    force += dist > 0f ? diff / (dist * dist) : Random.onUnitSphere;
            }

            return force.normalized;
        }

        /// <summary>
        /// Blends <paramref name="desiredDirection"/> with the direction to the leader target according
        /// to the configured leader influence. Returns the input unchanged when there is no leader.
        /// </summary>
        /// <param name="desiredDirection">The steering direction computed from the flocking rules.</param>
        /// <returns>The direction after applying the leader influence.</returns>
        protected Vector3 CalculateLeaderForce(Vector3 desiredDirection) {
            if (LeaderTarget == null || leaderInfluence <= 0f)
                return desiredDirection;

            var toLeader = (LeaderTarget.position - transform.position).normalized;
            if (leaderInfluence >= 1f)
                return toLeader;

            return Vector3.Lerp(desiredDirection, toLeader, leaderInfluence).normalized;
        }

        /// <summary>Sets the direction the agent will steer towards on the next update.</summary>
        /// <param name="direction">The desired heading, expected to be normalized.</param>
        protected void ApplyDirection(Vector3 direction) {
            desiredDirection = direction;
        }
        #endregion
    }
}
