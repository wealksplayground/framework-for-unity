using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Enums;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.POCOs {
    /// <summary>
    /// A single kinematic force expressed as a direction (<see cref="Axis"/>) and a scalar magnitude
    /// (<see cref="Strength"/>). Producers such as gravity, jump, and movement mutate their own force each
    /// frame; <see cref="Components.KinematicForces"/> aggregates all forces of a <see cref="Type"/> into a
    /// single displacement.
    /// </summary>
    public class KinematicForce {
        /// <summary>The kind of force, fixed at construction. Determines which resolution bucket the force belongs to.</summary>
        public KinematicForceType Type { get; }

        /// <summary>
        /// Direction of the force. Expected to be unit-length for translation forces so that <see cref="Strength"/>
        /// alone governs the resulting speed.
        /// </summary>
        public Vector3 Axis { get; set; }

        /// <summary>Scalar magnitude of the force, interpreted as speed in units per second for translation forces.</summary>
        public float Strength { get; set; }

        /// <summary>Initializes a new instance of the <see cref="KinematicForce"/> class of the given type.</summary>
        /// <param name="type">The kind of force this instance represents.</param>
        public KinematicForce(KinematicForceType type) {
            Type = type;
        }
    }
}
