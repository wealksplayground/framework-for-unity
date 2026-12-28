using UnityEngine;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Common.Components {
    /// <summary>
    /// Smoothly resizes the character's collider between its original height and a crouched height over a fixed time.
    /// Supports <see cref="CapsuleCollider"/>, <see cref="BoxCollider"/>, and <see cref="SphereCollider"/>, keeping
    /// the collider's bottom anchored while it shrinks. Crouching and standing up are gated by can/should flags.
    /// </summary>
    public class Crouch {
        // Public events
        /// <summary>Raised while the crouch transition advances, with the normalized progress (0 standing, 1 fully crouched).</summary>
        public event System.Action<float> OnCrouching;

        // Public variables
        /// <summary>True while the collider is at least partially crouched (crouch progress is above zero).</summary>
        public bool IsCrouching => normalizedTime > 0f;

        // Private variables
        private readonly Collider collider;
        private readonly float originalHeight;
        private readonly float crouchHeight;
        private readonly float crouchTime;
        private readonly Vector3 originalCenter;
        private readonly Vector3 crouchCenter;
        private float normalizedTime;
        private bool canCrouch;
        private bool canUncrouch;
        private bool shouldCrouch;

        /// <summary>Initializes a new instance of the <see cref="Crouch"/> class and caches the collider's original dimensions.</summary>
        /// <param name="collider">Collider to resize. Must be a capsule, box, or sphere collider.</param>
        /// <param name="crouchHeight">Target height while crouched. Must be greater than zero and no larger than the original height.</param>
        /// <param name="crouchTime">Time in seconds for a full crouch or stand-up transition. Must be greater than zero.</param>
        /// <exception cref="System.ArgumentOutOfRangeException">Thrown when <paramref name="crouchHeight"/> or <paramref name="crouchTime"/> is not positive.</exception>
        /// <exception cref="System.ArgumentException">Thrown for an unsupported collider type or when <paramref name="crouchHeight"/> exceeds the original height.</exception>
        public Crouch(Collider collider, float crouchHeight, float crouchTime) {
            this.collider = collider;
            this.crouchHeight = crouchHeight;
            this.crouchTime = crouchTime;

            if (crouchHeight <= 0f)
                throw new System.ArgumentOutOfRangeException(nameof(crouchHeight));

            if (crouchTime <= 0f)
                throw new System.ArgumentOutOfRangeException(nameof(crouchTime));

            switch (collider) {
                case CapsuleCollider capsule:
                    originalHeight = capsule.height;
                    originalCenter = capsule.center;
                    break;
                case BoxCollider box:
                    originalHeight = box.size.y;
                    originalCenter = box.center;
                    break;
                case SphereCollider sphere:
                    originalHeight = sphere.radius * 2f;
                    originalCenter = sphere.center;
                    break;
                default:
                    var message = $"Collider type {collider.GetType().Name} is not supported by {nameof(Crouch)}.";
                    throw new System.ArgumentException(message, nameof(collider));
            }

            if (crouchHeight > originalHeight)
                throw new System.ArgumentException("Crouch height cannot be greater than the collider's original height.", nameof(crouchHeight));

            var originalBottom = originalCenter.y - originalHeight * 0.5f;
            crouchCenter = originalCenter;
            crouchCenter.y = originalBottom + crouchHeight * 0.5f;

            normalizedTime = 0;
            canCrouch = false;
            canUncrouch = false;
            shouldCrouch = false;
        }

        #region Public calls
        /// <summary>Sets whether the character is allowed to enter a crouch.</summary>
        /// <param name="canCrouch">True when crouching is permitted.</param>
        public void SetCanCrouch(bool canCrouch) {
            this.canCrouch = canCrouch;
        }

        /// <summary>Sets whether the crouch input is currently held.</summary>
        /// <param name="shouldCrouch">True while the crouch button is held.</param>
        public void SetShouldCrouch(bool shouldCrouch) {
            this.shouldCrouch = shouldCrouch;
        }

        /// <summary>
        /// Advances the crouch transition toward the crouched or standing height based on the can/should flags,
        /// and applies the interpolated dimensions to the collider.
        /// </summary>
        /// <param name="hit">Optional RaycastHit from a physics check.</param>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        public void Update(RaycastHit? hit, float deltaTime) {
            if (normalizedTime > 0)
                canUncrouch = !hit.HasValue;

            var direction = 0f;
            if (shouldCrouch && canCrouch && normalizedTime < 1f) direction = 1f;
            else if (!shouldCrouch && canUncrouch && normalizedTime > 0f) direction = -1f;

            if (direction != 0f) {
                normalizedTime = Mathf.Clamp01(normalizedTime + direction * deltaTime / crouchTime);
                ApplyCollider(normalizedTime);
                OnCrouching?.Invoke(normalizedTime);
            }
        }
        #endregion

        #region Private methods
        private void ApplyCollider(float t) {
            var height = Mathf.Lerp(originalHeight, crouchHeight, t);
            var center = Vector3.Lerp(originalCenter, crouchCenter, t);

            switch (collider) {
                case CapsuleCollider capsule:
                    capsule.height = height;
                    capsule.center = center;
                    break;
                case BoxCollider box:
                    var size = box.size;
                    size.y = height;
                    box.size = size;
                    box.center = center;
                    break;
                case SphereCollider sphere:
                    sphere.radius = height * 0.5f;
                    sphere.center = center;
                    break;
            }
        }
        #endregion
    }
}