using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Enums;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.POCOs;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Components {
    /// <summary>
    /// Produces a downward translation <see cref="KinematicForce"/> whose strength accumulates each frame until it
    /// reaches a terminal velocity. The gravity direction is normalized so that strength alone governs fall speed.
    /// </summary>
    public class KinematicGravity {
        // Public properties
        /// <summary>The translation force driven by this component, meant to be registered once with <see cref="KinematicForces"/>.</summary>
        public KinematicForce GravityForce => gravityForce;

        // Private variables
        private readonly KinematicForce gravityForce;
        private readonly float terminalVelocity;
        private float gravityStrength;

        /// <summary>Initializes a new instance of the <see cref="KinematicGravity"/> class.</summary>
        /// <param name="direction">Gravity direction; normalized internally. A zero vector leaves gravity disabled.</param>
        /// <param name="gravityStrength">Acceleration in units per second squared applied while airborne.</param>
        /// <param name="terminalVelocity">Maximum fall speed in units per second the accumulated strength is capped to.</param>
        public KinematicGravity(Vector3 direction, float gravityStrength, float terminalVelocity) {
            this.gravityStrength = gravityStrength;
            this.terminalVelocity = terminalVelocity;

            gravityForce = new KinematicForce(KinematicForceType.Translation) {
                Axis = Normalize(direction),
                Strength = 0
            };
        }

        #region Public calls
        /// <summary>Replaces the gravity direction and acceleration, resetting the accumulated fall speed to zero.</summary>
        /// <param name="direction">New gravity direction; normalized internally.</param>
        /// <param name="gravityStrength">New acceleration in units per second squared.</param>
        public void SetGravityParameters(Vector3 direction, float gravityStrength) {
            this.gravityStrength = gravityStrength;
            gravityForce.Axis = Normalize(direction);
            gravityForce.Strength = 0;
        }

        /// <summary>Overrides the current accumulated fall speed. Passing <c>0</c> is used to cancel gravity while grounded.</summary>
        /// <param name="gravityStrength">The fall speed to apply directly, in units per second.</param>
        public void SetGravity(float gravityStrength) {
            gravityForce.Strength = gravityStrength;
        }

        /// <summary>Accumulates fall speed by the configured acceleration, clamped to the terminal velocity.</summary>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        public void Update(float deltaTime) {
            gravityForce.Strength = Mathf.Min(gravityStrength * deltaTime + gravityForce.Strength, terminalVelocity);
        }
        #endregion

        #region Auxiliar functions
        // Strength alone governs fall speed (units/s), so the direction must be unit-length; guard the zero vector to leave gravity disabled.
        private static Vector3 Normalize(Vector3 direction) {
            return direction.sqrMagnitude > float.Epsilon ? direction.normalized : Vector3.zero;
        }
        #endregion
    }
}
