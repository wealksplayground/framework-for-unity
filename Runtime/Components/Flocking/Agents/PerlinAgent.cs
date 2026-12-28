using UnityEngine;

namespace WealksPlayground.Components.Flocking.Runtime.Agents {
    /// <summary>
    /// Agent that layers Perlin-noise wandering on top of cohesion and separation, yielding organic,
    /// smoothly meandering swarm motion. Each instance uses a random noise offset for variety.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Flocking/Agents/PerlinAgent")]
    internal class PerlinAgent : FlockingAgent {
        // Editor variables
        /// <summary>Weight applied to the cohesion steering.</summary>
        [SerializeField]
        private float cohesionStrength;
        /// <summary>Weight applied to the separation steering.</summary>
        [SerializeField]
        private float separationStrength;
        /// <summary>Distance below which neighbors contribute to the separation force.</summary>
        [SerializeField]
        private float separationDistance;
        /// <summary>Spatial scale of the Perlin noise sampled for wandering.</summary>
        [SerializeField]
        private float perlinScale;
        /// <summary>Weight of the Perlin-noise wandering direction.</summary>
        [SerializeField]
        private float perlinStrength;
        /// <summary>Multiplier applied to time when advancing through the noise field.</summary>
        [SerializeField]
        private float speedFactor;

        // Private variables
        private Vector2 perlinOffset;

        private void Awake() {
            perlinOffset = new Vector2(Random.Range(0f, 1000f), Random.Range(0f, 1000f));
        }

        internal override void RecalculateDirection() {
            var neighbors = GetNeighbors();
            var cohesion = CalculateCohesion(neighbors) * cohesionStrength;
            var separation = CalculateSeparation(neighbors, separationDistance) * separationStrength;

            var time = Time.time * speedFactor;
            var nx = Mathf.PerlinNoise(perlinOffset.x + time * perlinScale, 0f) * 2f - 1f;
            var ny = Mathf.PerlinNoise(0f, perlinOffset.y + time * perlinScale) * 2f - 1f;
            var nz = Mathf.PerlinNoise(perlinOffset.x + time * perlinScale, perlinOffset.y + time * perlinScale) * 2f - 1f;
            var perlin = new Vector3(nx, ny, nz).normalized * perlinStrength;

            var desired = (cohesion + separation + perlin).normalized;
            desired = CalculateLeaderForce(desired);
            ApplyDirection(desired);
        }
    }
}
