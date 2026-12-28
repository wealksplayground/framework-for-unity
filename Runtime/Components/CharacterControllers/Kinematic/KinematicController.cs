using System;
using UnityEngine;
using WealksPlayground.Components.CharacterControllers.Runtime.Common.Components;
using WealksPlayground.Components.CharacterControllers.Runtime.Common.Enums;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Components;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic.Enums;

namespace WealksPlayground.Components.CharacterControllers.Runtime.Kinematic {
    /// <summary>
    /// Abstract base for a kinematic character controller. It owns movement, crouch, jump, gravity,
    /// ground/head checks, force aggregation, and collision resolution, wiring them together and driving them from the
    /// Unity update loop. It is fully decoupled from the camera: it neither creates nor drives one and never rotates
    /// the character from look input. Movement consumes a ready world-space direction supplied through
    /// <see cref="SetMovementDirection"/>: the input layer owns input sanitization (dead zone, radial normalization)
    /// and any camera-relative basis, so the controller no longer owns a movement reference or resolves direction
    /// itself. It is deliberately input-agnostic: a concrete subclass feeds it by pushing values through the
    /// protected hooks (<see cref="SetMovementDirection"/>, <see cref="SetJump"/>, <see cref="SetCrouch"/>).
    /// </summary>
    /// <remarks>
    /// Requires a <see cref="Collider"/> on the same GameObject (capsule, box, or sphere). Lifecycle callbacks are
    /// exposed as <c>protected virtual</c> hooks (<see cref="OnAwake"/>, <see cref="OnStart"/>, <see cref="OnUpdate"/>);
    /// a subclass processes its input in <see cref="OnUpdate"/> before the frame resolves.
    /// Read-only motion state (<see cref="IsGrounded"/>, <see cref="NormalizedSpeed"/>) is exposed so external glue can
    /// drive camera-side effects such as a head-bob without the controller owning the camera.
    /// </remarks>
    [RequireComponent(typeof(Collider))]
    public abstract class KinematicController : MonoBehaviour {
        // Protected events
        /// <summary>Raised while the crouch transition advances, with the normalized progress (0 standing, 1 fully crouched). Subscribe in <see cref="OnAwake"/> to drive crouch-side effects such as lowering a camera anchor.</summary>
        protected event Action<float> OnCrouching {
            add => crouch.OnCrouching += value;
            remove => crouch.OnCrouching -= value;
        }

        /// <summary>Raised the instant a jump lifts off. Subscribe in <see cref="OnAwake"/> to drive jump-side effects such as an animation trigger.</summary>
        protected event Action OnJumped {
            add => jump.OnJumped += value;
            remove => jump.OnJumped -= value;
        }

        // Protected properties
        /// <summary>True when the character rested on walkable ground on the last resolved frame.</summary>
        protected bool IsGrounded => isGrounded;

        /// <summary>True when ground lies within the step height below the feet; looser than <see cref="IsGrounded"/> so it stays set while the controller is stepped up over stairs. Use it for state/animation (e.g. an in-air flag), never for physics.</summary>
        protected bool IsNearGround => isNearGround;

        /// <summary>
        /// Horizontal speed on the last resolved frame scaled to the range [0, 1] against the maximum speed. External
        /// glue reads it to feed a camera head-bob with the same value the controller resolves internally.
        /// </summary>
        protected float NormalizedSpeed => normalizedSpeed;

        /// <summary>Current maximum horizontal speed the movement is clamped to this frame.</summary>
        protected float MovementMaxSpeed => movementMaxSpeed;

        // Editor variables
        [Header("Movement settings")]
        [SerializeField]
        private float defaultSpeed = 3f;
        [SerializeField]
        private float acceleration = 15f;
        [SerializeField]
        private float deceleration = 25f;

        [Header("Jump settings")]
        [SerializeField]
        private float jumpStrength = 5f;
        [SerializeField]
        private float jumpTime = 0.33f;
        [SerializeField]
        private float jumpDecay = 10f;

        [Header("Crouch settings")]
        [SerializeField]
        private float crouchHeight = 0.95f;
        [SerializeField]
        private float crouchTime = 0.33f;

        [Header("Gravity settings")]
        [SerializeField]
        private Vector3 gravityDirection = Vector3.down;
        [SerializeField]
        private float gravityStrength = 9.8f;
        [SerializeField]
        private float gravityTerminalVelocity = 29.4f;

        [Header("Collisions settings")]
        [SerializeField]
        private float skinWidth = 0.01f;
        [SerializeField]
        private float stepHeight = 0.35f;
        [SerializeField]
        private LayerMask groundCheckLayerMask = Physics.DefaultRaycastLayers;
        [SerializeField]
        private float groundCheckMaxSlopeAngle = 55f;
        [SerializeField]
        private float ceilingMaxSlopeAngle = 35f;

        // Private variables
        private PhysicsCheck physicsCheck;
        private KinematicMovement movement;
        private Crouch crouch;
        private KinematicCollisionResolver collisionResolver;
        private GroundCheck groundCheck;
        private HeadCheck headCheck;
        private KinematicGravity gravity;
        private KinematicJump jump;
        private KinematicForces forces;
        private bool isGrounded;
        private bool isNearGround;
        private float movementMaxSpeed;
        private float normalizedSpeed;
        private Vector3 movementDirection;

        #region Unity methods
        private void Awake() {
            var collider = GetComponent<Collider>();

            physicsCheck = new PhysicsCheck(collider, groundCheckLayerMask, PhysicsChecks.GroundCheck | PhysicsChecks.CeilingCheck | PhysicsChecks.StandCheck, skinWidth, stepHeight);
            movement = new KinematicMovement(defaultSpeed, acceleration, deceleration);
            crouch = new Crouch(collider, crouchHeight, crouchTime);
            collisionResolver = new KinematicCollisionResolver(collider, groundCheckLayerMask, skinWidth, groundCheckMaxSlopeAngle, stepHeight);
            groundCheck = new GroundCheck(collider, groundCheckMaxSlopeAngle, skinWidth * 3f, skinWidth * 3f + stepHeight);
            headCheck = new HeadCheck(ceilingMaxSlopeAngle);
            gravity = new KinematicGravity(gravityDirection, gravityStrength, gravityTerminalVelocity);
            jump = new KinematicJump(jumpStrength, jumpTime, jumpDecay);
            forces = new KinematicForces();
            SetMovementSpeed(defaultSpeed);

            OnAwake();
        }

        private void Start() {
            forces.AddForce(movement.TranslationForce);
            forces.AddForce(gravity.GravityForce);
            forces.AddForce(jump.JumpForce);

            crouch.SetCanCrouch(true);
            InitializeGroundState();

            OnStart();
        }

        private void Update() {
            // In a paused game, a press would start a jump that waits for the game to go on.
            if (Time.deltaTime > 0f) Tick(Time.deltaTime);
        }
        #endregion

        #region Internal methods
        internal void Tick(float deltaTime) {
            OnUpdate(deltaTime);

            var physicsCheckResult = physicsCheck.CheckHits();

            isGrounded = groundCheck.CheckIsGround(physicsCheckResult.Ground, out var groundNormal, out var groundAngle);
            isNearGround = groundCheck.CheckIsNearGround(physicsCheckResult.Ground);
            // Landing ends the jump although its impulse has not run out. Otherwise, a press right before it would be lost.
            if (isGrounded && gravity.GravityForce.Strength > jump.JumpForce.Strength) jump.StopForce();
            if (isGrounded || collisionResolver.HasSteppedUp) gravity.SetGravity(0);
            else gravity.Update(deltaTime);

            movement.Update(movementDirection, deltaTime);

            var isHeadBlocked = headCheck.CheckIsBlocked(physicsCheckResult.Ceiling);
            jump.SetCanJump(isGrounded && !isHeadBlocked);
            if (isHeadBlocked) jump.StopForce();
            jump.Update(deltaTime);

            crouch.Update(physicsCheckResult.Stand, deltaTime);

            var deltaVelocity = forces.Resolve(KinematicForceType.Translation, deltaTime);
            transform.position = collisionResolver.Resolve(transform.position, deltaVelocity, isGrounded, isNearGround, groundNormal, groundAngle);

            var currentHorizontalSpeed = movement.TranslationForce.Strength;
            normalizedSpeed = movementMaxSpeed > 0f ? Mathf.Clamp01(currentHorizontalSpeed / movementMaxSpeed) : 0f;
        }
        #endregion

        #region Protected methods
        /// <summary>
        /// Sets the world-space direction the controller should move along this frame. The input layer supplies it
        /// already sanitized (dead zone, radial normalization) and oriented against its chosen basis (for example the
        /// camera's horizontal plane), so the controller consumes it directly without resolving direction itself.
        /// </summary>
        /// <param name="direction">World-space movement direction with the input magnitude preserved.</param>
        protected void SetMovementDirection(Vector3 direction) {
            movementDirection = direction;
        }

        /// <summary>Sets the maximum horizontal speed the movement is clamped to and caches it for normalized-speed reporting.</summary>
        /// <param name="speed">New maximum horizontal speed.</param>
        protected void SetMovementSpeed(float speed) {
            movementMaxSpeed = speed;
            movement.SetMaxSpeed(speed);
        }

        /// <summary>Sets whether the jump input is currently held.</summary>
        /// <param name="held">True while the jump button is held.</param>
        protected void SetJump(bool held) {
            jump.SetShouldJump(held);
        }

        /// <summary>Sets whether the crouch input is currently held.</summary>
        /// <param name="held">True while the crouch button is held.</param>
        protected void SetCrouch(bool held) {
            crouch.SetShouldCrouch(held);
        }

        /// <summary>Called at the end of <c>Awake</c>, after all components are wired.</summary>
        protected virtual void OnAwake() { }

        /// <summary>Called at the end of <c>Start</c>, after forces are registered.</summary>
        protected virtual void OnStart() { }

        /// <summary>Called at the start of <c>Update</c>, before the frame is resolved; process input here. Not called while the game is paused.</summary>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        protected virtual void OnUpdate(float deltaTime) { }
        #endregion

        #region Private methods
        // Seed the ground state before the first OnUpdate so a character placed on the floor does not report airborne on
        // the first frame (the per-frame checks only run later in Update, after subclasses have already read the state).
        private void InitializeGroundState() {
            var physicsCheckResult = physicsCheck.CheckHits();
            isGrounded = groundCheck.CheckIsGround(physicsCheckResult.Ground, out _, out _);
            isNearGround = groundCheck.CheckIsNearGround(physicsCheckResult.Ground);
        }
        #endregion
    }
}
