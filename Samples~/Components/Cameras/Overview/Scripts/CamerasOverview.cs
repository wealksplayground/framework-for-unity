using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using WealksPlayground.Components.Cameras.Runtime;

namespace WealksPlayground.Components.Cameras.Samples {
    /// <summary>Follows the same target with the four cameras of the module, which share one Camera component.</summary>
    public class CamerasOverview : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private FirstPersonCamera firstPersonCamera;
        [SerializeField]
        private ShoulderCamera shoulderCamera;
        [SerializeField]
        private ThirdPersonCamera thirdPersonCamera;
        [SerializeField]
        private TopDownCamera topDownCamera;
        [SerializeField]
        private CharacterController[] targets;
        [SerializeField]
        private float speed;
        [SerializeField]
        private float lookSpeed;
        [SerializeField]
        private Vector3 raisedFocusOffset;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private Button[] cameraButtons;
        [SerializeField]
        private Button orientationButton;
        [SerializeField]
        private Button swapShoulderButton;
        [SerializeField]
        private Button focusOffsetButton;
        [SerializeField]
        private Button[] topDownButtons;
        [SerializeField]
        private Color labelColor;
        [SerializeField]
        private Color selectedLabelColor;
        [SerializeField]
        private Color disabledLabelColor;

        // Private variables
        private CameraComponent[] cameras;
        private CameraComponent activeCamera;
        private int targetIndex;
        private float armLength = 12f;
        private float horizontalAngle = 45f;
        private float verticalAngle = 50f;
        private bool isFocusRaised;

        #region Unity methods
        private void Awake() {
            cameras = new CameraComponent[] { firstPersonCamera, shoulderCamera, thirdPersonCamera, topDownCamera };
        }

        private void Start() {
            thirdPersonCamera.SetOrientation(0f, 20f);
            UseThirdPerson();
        }

        private void Update() {
            MoveTarget();
            Look();
            stateText.text = $"Camera: {activeCamera.GetType().Name}\nTarget: {activeCamera.Target.name}\n" +
                $"Yaw: {activeCamera.transform.eulerAngles.y:0}°\nPitch: {activeCamera.transform.eulerAngles.x:0}°";
        }
        #endregion

        #region Public methods
        public void UseFirstPerson() {
            SetCamera(firstPersonCamera);
        }

        public void UseShoulder() {
            SetCamera(shoulderCamera);
        }

        public void UseThirdPerson() {
            SetCamera(thirdPersonCamera);
        }

        public void UseTopDown() {
            SetCamera(topDownCamera);
        }

        public void ChangeTarget() {
            targetIndex = (targetIndex + 1) % targets.Length;
            foreach (var cameraComponent in cameras)
                cameraComponent.SetTarget(targets[targetIndex].transform);
            ShowTargets();
        }

        // The top-down camera has its own angles instead of an orientation.
        public void LookNorth() {
            firstPersonCamera.SetOrientation(0f, 0f);
            shoulderCamera.SetOrientation(0f, 10f);
            thirdPersonCamera.SetOrientation(0f, 20f);
        }

        public void SwapShoulder() {
            shoulderCamera.SwapShoulder();
        }

        public void ToggleFocusOffset() {
            isFocusRaised = !isFocusRaised;
            var offset = isFocusRaised ? raisedFocusOffset : Vector3.up;
            shoulderCamera.SetFocusOffset(offset);
            topDownCamera.SetFocusOffset(offset);
        }

        public void ChangeArmLength() {
            armLength = armLength < 12f ? 12f : 7f;
            topDownCamera.SetArmLength(armLength);
        }

        public void TurnTopDown() {
            horizontalAngle += 45f;
            topDownCamera.SetHorizontalAngle(horizontalAngle);
        }

        public void ChangeVerticalAngle() {
            verticalAngle = verticalAngle < 60f ? 85f : 50f;
            topDownCamera.SetVerticalAngle(verticalAngle);
        }
        #endregion

        #region Private methods
        private void SetCamera(CameraComponent newCamera) {
            activeCamera = newCamera;
            foreach (var cameraComponent in cameras)
                cameraComponent.enabled = cameraComponent == newCamera;
            ShowTargets();
            ShowButtons();
        }

        // Only the options that the active camera has can be pressed.
        private void ShowButtons() {
            // The camera buttons have the red sprite as the disabled one, so the active camera is red.
            for (var i = 0; i < cameras.Length; i++)
                SetButton(cameraButtons[i], cameras[i] != activeCamera, selectedLabelColor);

            var isShoulder = activeCamera == shoulderCamera;
            var isTopDown = activeCamera == topDownCamera;
            SetButton(orientationButton, !isTopDown, disabledLabelColor);
            SetButton(swapShoulderButton, isShoulder, disabledLabelColor);
            SetButton(focusOffsetButton, isShoulder || isTopDown, disabledLabelColor);
            foreach (var button in topDownButtons)
                SetButton(button, isTopDown, disabledLabelColor);
        }

        private void SetButton(Button button, bool isInteractable, Color notInteractableColor) {
            button.interactable = isInteractable;
            button.GetComponentInChildren<TMP_Text>().color = isInteractable ? labelColor : notInteractableColor;
        }

        // In first person the camera is inside the target, so it is hidden.
        private void ShowTargets() {
            for (var i = 0; i < targets.Length; i++)
                targets[i].GetComponentInChildren<Renderer>().enabled = activeCamera != firstPersonCamera || i != targetIndex;
        }

        private void MoveTarget() {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var input = new Vector3(keyboard.dKey.value - keyboard.aKey.value, 0f, keyboard.wKey.value - keyboard.sKey.value);
            var direction = Quaternion.Euler(0f, activeCamera.transform.eulerAngles.y, 0f) * Vector3.ClampMagnitude(input, 1f);
            targets[targetIndex].SimpleMove(speed * direction);
            firstPersonCamera.SetMotion(direction.magnitude, true);
        }

        private void Look() {
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
                activeCamera.HandleInput(lookSpeed * mouse.delta.ReadValue());
        }
        #endregion
    }
}
