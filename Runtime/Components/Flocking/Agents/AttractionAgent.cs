using UnityEngine;

namespace WealksPlayground.Components.Flocking.Runtime.Agents {
    /// <summary>
    /// Agent that is pulled towards the hive's center while separating from close neighbors, forming
    /// a swarm that orbits and clusters around the hive origin.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Flocking/Agents/AttractionAgent")]
    internal class AttractionAgent : FlockingAgent {
        // Editor variables
        /// <summary>Weight of the pull towards the hive center.</summary>
        [SerializeField]
        private float attractionStrength;
        /// <summary>Distance below which neighbors contribute to the separation force.</summary>
        [SerializeField]
        private float separationDistance;
        /// <summary>Weight applied to the separation steering.</summary>
        [SerializeField]
        private float separationStrength;

        internal override void RecalculateDirection() {
            var neighbors = GetNeighbors();
            var separation = CalculateSeparation(neighbors, separationDistance) * separationStrength;

            var attraction = Hive == null ?
                Vector3.zero :
                (Hive.transform.position - transform.position).normalized * attractionStrength;

            var desired = (attraction + separation).normalized;
            desired = CalculateLeaderForce(desired);
            ApplyDirection(desired);
        }
    }
}
