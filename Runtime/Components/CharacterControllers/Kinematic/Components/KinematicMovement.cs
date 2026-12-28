using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Enums;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.POCOs;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Components {
    /// <summary>
    /// Produces the horizontal translation <see cref="KinematicForce"/> for the controller. Each frame it moves the
    /// current velocity toward a target velocity (direction × max speed) using acceleration when speeding up and
    /// deceleration when stopping or reversing, then exposes the result as a force axis and strength.
    /// </summary>
    internal class KinematicMovement {
        // Public properties
        /// <summary>The horizontal translation force driven by this component, meant to be registered once with <see cref="KinematicForces"/>.</summary>
        public KinematicForce TranslationForce => translationForce;

        // Private variables
        private readonly KinematicForce translationForce;
        private float maxSpeed;
        private float acceleration;
        private float deceleration;
        private Vector3 currentVelocity;

        /// <summary>Initializes a new instance of the <see cref="KinematicMovement"/> class.</summary>
        /// <param name="maxSpeed">Maximum horizontal speed in units per second.</param>
        /// <param name="acceleration">Rate in units per second squared used when speeding up toward the target velocity.</param>
        /// <param name="deceleration">Rate in units per second squared used when stopping or reversing direction.</param>
        public KinematicMovement(float maxSpeed, float acceleration, float deceleration) {
            this.maxSpeed = maxSpeed;
            this.acceleration = acceleration;
            this.deceleration = deceleration;

            currentVelocity = Vector3.zero;

            translationForce = new KinematicForce(KinematicForceType.Translation) {
                Axis = Vector3.zero,
                Strength = 0
            };
        }

        #region Public calls
        /// <summary>Updates the maximum horizontal speed, for example to slow the character down while crouching.</summary>
        /// <param name="maxSpeed">New maximum horizontal speed in units per second.</param>
        public void SetMaxSpeed(float maxSpeed) {
            this.maxSpeed = maxSpeed;
        }

        /// <summary>Overrides the current velocity and force directly, bypassing acceleration. Useful for scripted impulses.</summary>
        /// <param name="direction">Movement direction; normalized for the force axis.</param>
        /// <param name="strength">Speed in units per second to apply along <paramref name="direction"/>.</param>
        public void ForceMovement(Vector3 direction, float strength) {
            currentVelocity = direction * strength;
            translationForce.Axis = direction.normalized;
            translationForce.Strength = strength;
        }

        /// <summary>
        /// Moves the current velocity toward the target velocity for this frame and writes the result into the force.
        /// Deceleration is used when there is no input or the target opposes the current velocity; acceleration otherwise.
        /// </summary>
        /// <param name="direction">Desired world-space move direction for this frame (zero to stop).</param>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        public void Update(Vector3 direction, float deltaTime) {
            var targetVelocity = direction * maxSpeed;
            var shouldDeacelerate = direction == Vector3.zero || Vector3.Dot(currentVelocity, targetVelocity) < 0f;
            currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, (shouldDeacelerate ? deceleration : acceleration) * deltaTime);

            translationForce.Axis = currentVelocity.normalized;
            translationForce.Strength = currentVelocity.magnitude;
        }
        #endregion
    }
}
