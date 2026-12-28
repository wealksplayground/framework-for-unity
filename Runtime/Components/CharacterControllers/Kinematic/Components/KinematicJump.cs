using System;
using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Enums;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.POCOs;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Components {
    /// <summary>
    /// Produces an upward translation <see cref="KinematicForce"/> for jumping. On lift-off it applies an initial
    /// impulse, then keeps accumulating strength while the jump is held up to a maximum time (variable-height jump),
    /// and finally decays the strength back to zero. <see cref="StopForce"/> cancels the jump instantly, for example
    /// when the head hits a ceiling.
    /// </summary>
    public class KinematicJump {
        // Public events
        /// <summary>Raised the instant a jump lifts off, right after the initial impulse is applied. Subscribe to drive jump-side effects such as an animation trigger.</summary>
        public event Action OnJumped;

        // Public properties
        /// <summary>The upward translation force driven by this component, meant to be registered once with <see cref="KinematicForces"/>.</summary>
        public KinematicForce JumpForce => jumpForce;

        // Private variables
        private readonly float jumpStrength;
        private readonly float jumpTime;
        private readonly float jumpDecay;
        private readonly KinematicForce jumpForce;
        private float elapsedTime;
        private bool canJump;
        private bool shouldJump;
        private bool isJumping;

        /// <summary>Initializes a new instance of the <see cref="KinematicJump"/> class.</summary>
        /// <param name="jumpStrength">Initial impulse and per-second accumulation rate while the jump is held.</param>
        /// <param name="jumpTime">Maximum time in seconds the jump can keep accumulating strength.</param>
        /// <param name="jumpDecay">Rate in units per second at which the strength decays once the jump ends.</param>
        public KinematicJump(float jumpStrength, float jumpTime, float jumpDecay) {
            this.jumpStrength = jumpStrength;
            this.jumpTime = jumpTime;
            this.jumpDecay = jumpDecay;
            elapsedTime = 0f;
            canJump = false;
            shouldJump = false;
            isJumping = false;

            jumpForce = new KinematicForce(KinematicForceType.Translation) {
                Axis = Vector3.up,
                Strength = 0f
            };
        }

        #region Public calls
        /// <summary>Sets whether a jump may start (typically driven by the grounded state). Ignored while a jump is in progress.</summary>
        /// <param name="canJump">True when the character is allowed to begin a jump.</param>
        public void SetCanJump(bool canJump) {
            if (!isJumping)
                this.canJump = canJump;
        }

        /// <summary>Sets whether the jump input is currently held. Holding extends the jump up to <c>jumpTime</c>.</summary>
        /// <param name="shouldJump">True while the jump button is held.</param>
        public void SetShouldJump(bool shouldJump) {
            this.shouldJump = shouldJump;
        }

        /// <summary>
        /// Cancels the jump immediately, zeroing the force and ending the accumulation phase.
        /// Used when the head is blocked so the character stops rising into a ceiling.
        /// </summary>
        public void StopForce() {
            elapsedTime = jumpTime;
            jumpForce.Strength = 0f;
            isJumping = false;
        }

        /// <summary>
        /// Advances the jump state machine: starts the jump when requested, accumulates strength while held within
        /// the time window, then decays the strength back to zero.
        /// </summary>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        public void Update(float deltaTime) {
            if (shouldJump && canJump && !isJumping)
                StartJump();

            if (shouldJump && isJumping && elapsedTime < jumpTime) {
                elapsedTime += deltaTime;
                jumpForce.Strength += jumpStrength * deltaTime;
            } else if (jumpForce.Strength > 0f) {
                jumpForce.Strength -= jumpDecay * deltaTime;
                if (jumpForce.Strength < 0f) StopJump();
            }
        }
        #endregion

        #region Private methods
        private void StartJump() {
            elapsedTime = 0;
            canJump = false;
            isJumping = true;
            jumpForce.Strength = jumpStrength;
            OnJumped?.Invoke();
        }

        private void StopJump() {
            jumpForce.Strength = 0f;
            isJumping = false;
        }
        #endregion
    }
}
