using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Enums;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.POCOs;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Components {
    /// <summary>
    /// Aggregates <see cref="KinematicForce"/> instances grouped by <see cref="KinematicForceType"/> and resolves
    /// them into a single per-frame displacement. Producers register their force once and mutate it in place;
    /// <see cref="Resolve"/> sums every force of a type and integrates it over the frame delta.
    /// </summary>
    public class KinematicForces {
        // Private variables
        private readonly Dictionary<KinematicForceType, HashSet<KinematicForce>> forces;

        /// <summary>Initializes a new instance of the <see cref="KinematicForces"/> class.</summary>
        public KinematicForces() {
            forces = new Dictionary<KinematicForceType, HashSet<KinematicForce>>();
        }

        #region Public calls
        /// <summary>Registers a force so it is included in future <see cref="Resolve"/> calls for its type.</summary>
        /// <param name="force">The force to add. The same reference can be mutated by its producer after registration.</param>
        public void AddForce(KinematicForce force) {
            if (!forces.ContainsKey(force.Type)) forces[force.Type] = new HashSet<KinematicForce> { force };
            else forces[force.Type].Add(force);
        }

        /// <summary>Removes a previously registered force. Empty type buckets are discarded.</summary>
        /// <param name="force">The force to remove.</param>
        public void RemoveForce(KinematicForce force) {
            if (forces.TryGetValue(force.Type, out var forceSet) && forceSet.Remove(force) && forceSet.Count == 0)
                forces.Remove(force.Type);
        }

        /// <summary>
        /// Sums every registered force of the given type as a velocity (<c>Strength * Axis</c>) and integrates it
        /// over the frame to produce a displacement (<c>velocity * deltaTime</c>).
        /// </summary>
        /// <param name="type">The force type to resolve.</param>
        /// <param name="deltaTime">Frame delta time in seconds used to convert velocity into displacement.</param>
        /// <returns>The combined displacement for this frame, or <see cref="Vector3.zero"/> when no forces are registered.</returns>
        public Vector3 Resolve(KinematicForceType type, float deltaTime) {
            var translationForces = Vector3.zero;
            if (forces.TryGetValue(type, out var typeForces))
                foreach (var force in typeForces)
                    translationForces += force.Strength * force.Axis;

            return translationForces * deltaTime;
        }
        #endregion
    }
}
