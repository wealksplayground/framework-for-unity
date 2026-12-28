using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Components.Flocking.Runtime.Agents {
    /// <summary>
    /// Boid variant that only reacts to neighbors falling within a frontal vision cone, producing a
    /// more directional, sight-driven flocking behavior.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Flocking/Agents/VisionBasedAgent")]
    internal class VisionBasedAgent : FlockingAgent {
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
        /// <summary>Full field-of-view angle, in degrees, of the frontal vision cone.</summary>
        [SerializeField, Range(0f, 360f)]
        private float visionAngle;

        // Private variables
        private readonly List<FlockingAgent> visionBuffer = new();

        /// <summary>Filters the spatial neighbors down to those lying inside the frontal vision cone defined by <see cref="visionAngle"/>.</summary>
        /// <returns>A reused buffer containing only the visible neighbors.</returns>
        protected override List<FlockingAgent> GetNeighbors() {
            var spatial = base.GetNeighbors();
            var halfAngle = visionAngle * 0.5f;
            var cosHalfAngle = Mathf.Cos(halfAngle * Mathf.Deg2Rad);
            var position = transform.position;
            var forward = transform.forward;

            visionBuffer.Clear();
            foreach (var n in spatial) {
                var direction = (n.transform.position - position).normalized;
                if (Vector3.Dot(forward, direction) >= cosHalfAngle)
                    visionBuffer.Add(n);
            }

            return visionBuffer;
        }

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
