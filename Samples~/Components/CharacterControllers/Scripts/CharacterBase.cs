using System;
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;
using WealksPlayground.Components.Cameras.Runtime;
using WealksPlayground.Components.CharacterControllers.Runtime.Common.Enums;
using WealksPlayground.Components.CharacterControllers.Runtime.Kinematic;
using PlayerInput = WealksPlayground.Components.CharacterControllers.Runtime.Common.Components.PlayerInput;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>
    /// What the four characters share: the input, the speeds, the crouch, the jump and the animations. Each character adds
    /// its camera and where its body looks. It stands still until a controller possesses it.
    /// </summary>
    public abstract class CharacterBase : KinematicController, IPawn {
        // Range of the Speed parameter of the animations that goes from idle to run. The rest goes from run to sprint.
        private const float RUN_ANIMATION_RANGE = 0.66f;

        // Public events
        public event Action Jumped;
        public event Action<float> CrouchAdvanced;

        // Public properties
        public new bool IsGrounded => base.IsGrounded;
        public new bool IsNearGround => base.IsNearGround;
        public new float NormalizedSpeed => base.NormalizedSpeed;
        public new float MovementMaxSpeed => base.MovementMaxSpeed;

        /// <summary>Holds the sprint without a device, as an on-screen button would do. The crouch and the jump have theirs.</summary>
        public bool IsSprintHeld { get; set; }
        public bool IsCrouchHeld { get; set; }
        public bool IsJumpHeld { get; set; }

        // Protected properties
        protected abstract CameraComponent FollowCamera { get; }

        // Editor variables
        [Header("Input settings")]
        [SerializeField]
        private InputActionAsset inputActions;
        [SerializeField]
        private float inputDeadZone;
        [SerializeField]
        private float gamepadLookSpeed;

        [Header("Speed settings")]
        [SerializeField]
        private float normalSpeed;
        [SerializeField]
        private float sprintSpeed;
        [SerializeField]
        private float sneakSpeed;
        [SerializeField]
        private float rotationSmoothTime;

        [Header("Body settings")]
        [SerializeField]
        private Transform body;
        [SerializeField]
        private float crouchedBodyScale;
        [SerializeField, Tooltip("What the camera follows. As a child of the body, it goes down when the character crouches.")]
        private Transform cameraTarget;

        [Header("Animation settings (optional)")]
        [SerializeField]
        private Animator animator;
        [SerializeField]
        private float speedDampTime;

        // Private variables
        private readonly int speedParameter = Animator.StringToHash("Speed");
        private readonly int crouchParameter = Animator.StringToHash("IsCrouching");
        private readonly int inAirParameter = Animator.StringToHash("IsInAir");
        private readonly int jumpParameter = Animator.StringToHash("Jump");
        private InputActionAsset actions;
        private InputAction movementAction;
        private InputAction lookAction;
        private InputAction sprintAction;
        private InputAction crouchAction;
        private InputAction jumpAction;
        private PlayerInput movementInput;
        private bool isPossessed;
        private float yawVelocity;

        #region Unity methods
        private void OnDestroy() {
            Destroy(actions);
        }
        #endregion

        #region Public methods
        public virtual void OnPossessed(IController controller) {
            isPossessed = true;
            actions.Enable();
            FollowCamera.gameObject.SetActive(true);
            FollowCamera.SetTarget(cameraTarget);
        }

        public virtual void OnUnpossessed(IController controller) {
            isPossessed = false;

            // A controller also releases a character that has been destroyed, when it possesses the next one.
            if (this != null) {
                actions.Disable();
                FollowCamera.gameObject.SetActive(false);

                IsSprintHeld = IsCrouchHeld = IsJumpHeld = false;
                SetMovementDirection(Vector3.zero);
                SetCrouch(false);
                SetJump(false);
            }
        }
        #endregion

        #region Protected methods
        protected override void OnAwake() {
            // Each character has its own copy of the actions, so releasing one does not stop the input of another.
            actions = Instantiate(inputActions);
            movementAction = actions.FindAction("Movement", true);
            lookAction = actions.FindAction("Look", true);
            sprintAction = actions.FindAction("Sprint", true);
            crouchAction = actions.FindAction("Crouch", true);
            jumpAction = actions.FindAction("Jump", true);
            movementInput = new PlayerInput(inputDeadZone, InputNormalizationType.Radial);

            OnJumped += HandleJump;
            OnCrouching += HandleCrouch;
            FollowCamera.gameObject.SetActive(false);
        }

        protected override void OnUpdate(float deltaTime) {
            var isCrouching = false;
            if (isPossessed) {
                isCrouching = IsCrouchHeld || crouchAction.IsPressed();
                var isSprinting = !isCrouching && (IsSprintHeld || sprintAction.IsPressed());
                movementInput.SetInput(movementAction.ReadValue<Vector2>());
                var direction = GetCameraDirection(movementInput.GetInput());

                SetMovementDirection(direction);
                SetMovementSpeed(isCrouching ? sneakSpeed : isSprinting ? sprintSpeed : normalSpeed);
                SetCrouch(isCrouching);
                SetJump(IsJumpHeld || jumpAction.IsPressed());
                Look(deltaTime);
                TurnBody(direction, deltaTime);
            }

            UpdateAnimator(isCrouching, deltaTime);
        }

        /// <summary>Turns the body to where the character walks. While it stands still, it keeps looking the same way.</summary>
        protected virtual void TurnBody(Vector3 direction, float deltaTime) {
            if (direction != Vector3.zero)
                TurnBodyTo(Quaternion.LookRotation(direction).eulerAngles.y, deltaTime);
        }

        protected void TurnBodyTo(float yaw, float deltaTime) {
            var smoothYaw = Mathf.SmoothDampAngle(transform.eulerAngles.y, yaw, ref yawVelocity, rotationSmoothTime, Mathf.Infinity, deltaTime);
            transform.rotation = Quaternion.Euler(0f, smoothYaw, 0f);
        }
        #endregion

        #region Private methods
        // The stick pushed up walks away from the camera, wherever it looks.
        private Vector3 GetCameraDirection(Vector2 input) {
            var cameraYaw = Quaternion.Euler(0f, FollowCamera.transform.eulerAngles.y, 0f);
            return cameraYaw * new Vector3(input.x, 0f, input.y);
        }

        private void Look(float deltaTime) {
            // The mouse gives how much it has moved in the frame, and the stick how far it is pushed.
            var look = lookAction.ReadValue<Vector2>();
            var isMouse = lookAction.activeControl?.device is Pointer;
            FollowCamera.HandleInput(isMouse ? look : gamepadLookSpeed * deltaTime * look);
        }

        private void HandleJump() {
            if (animator != null)
                animator.SetTrigger(jumpParameter);
            Jumped?.Invoke();
        }

        // A body without animations gets shorter to crouch.
        private void HandleCrouch(float progress) {
            if (body != null)
                body.localScale = new Vector3(1f, Mathf.Lerp(1f, crouchedBodyScale, progress), 1f);
            CrouchAdvanced?.Invoke(progress);
        }

        private void UpdateAnimator(bool isCrouching, float deltaTime) {
            if (animator != null) {
                animator.SetFloat(speedParameter, GetAnimationSpeed(isCrouching), speedDampTime, deltaTime);
                animator.SetBool(crouchParameter, isCrouching);
                animator.SetBool(inAirParameter, !IsNearGround);
            }
        }

        private float GetAnimationSpeed(bool isCrouching) {
            var speed = NormalizedSpeed * MovementMaxSpeed;
            if (isCrouching)
                return Mathf.InverseLerp(0f, sneakSpeed, speed);

            var run = Mathf.InverseLerp(0f, normalSpeed, speed);
            var sprint = Mathf.InverseLerp(normalSpeed, sprintSpeed, speed);
            return Mathf.Lerp(RUN_ANIMATION_RANGE * run, 1f, sprint);
        }
        #endregion
    }
}
