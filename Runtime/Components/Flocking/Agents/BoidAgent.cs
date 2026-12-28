using UnityEngine;

namespace WealksPlayground.Components.Flocking.Runtime.Agents {
    /// <summary>
    /// Classic boid agent that combines weighted alignment, cohesion and separation from all
    /// neighbors within its radius, then applies the leader influence.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Flocking/Agents/BoidAgent")]
    internal class BoidAgent : FlockingAgent {
        // Editor variables
        /// <summary>Weight applied to the alignment steering.</summary>
        [SerializeField]
        private float alignmentStrength;
        /// <summary>Weight applied to the cohesion steering.</summary>
        [SerializeField]
        private float cohesionStrength;
        /// <summary>Weight applied to the separation steering.</summary>
        [SerializeField]
        private float separationStrength;
        /// <summary>Distance below which neighbors contribute to the separation force.</summary>
        [SerializeField]
        private float separationDistance;

        internal override void RecalculateDirection() {
            var neighbors = GetNeighbors();
            var alignment = CalculateAlignment(neighbors) * alignmentStrength;
            var cohesion = CalculateCohesion(neighbors) * cohesionStrength;
            var separation = CalculateSeparation(neighbors, separationDistance) * separationStrength;

            var desired = (alignment + cohesion + separation).normalized;
            desired = CalculateLeaderForce(desired);
            ApplyDirection(desired);
        }
    }
}
