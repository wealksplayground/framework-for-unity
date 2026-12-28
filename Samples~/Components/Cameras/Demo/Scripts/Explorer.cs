using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Components.Cameras.Runtime;

namespace WealksPlayground.Components.Cameras.Samples {
    /// <summary>Character that walks where the camera looks. The camera gets closer when a wall is in the way.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class Explorer : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private ThirdPersonCamera followCamera;
        [SerializeField]
        private float speed;
        [SerializeField]
        private float turnSpeed;
        [SerializeField]
        private float lookSpeed;
        [SerializeField]
        private Transform goal;
        [SerializeField]
        private TMP_Text goalText;

        // Private variables
        private CharacterController controller;

        #region Unity methods
        private void Awake() {
            controller = GetComponent<CharacterController>();
        }

        private void Update() {
            Look();
            Walk();

            var distance = Vector3.Distance(transform.position, goal.position);
            goalText.text = distance < 1.5f ? "TREASURE FOUND" : $"TREASURE  {distance:0} M";
        }
        #endregion

        #region Private methods
        private void Look() {
            var mouse = Mouse.current;
            if (mouse != null && mouse.rightButton.isPressed)
                followCamera.HandleInput(lookSpeed * mouse.delta.ReadValue());
        }

        private void Walk() {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var input = new Vector3(keyboard.dKey.value - keyboard.aKey.value, 0f, keyboard.wKey.value - keyboard.sKey.value);
            var direction = Quaternion.Euler(0f, followCamera.transform.eulerAngles.y, 0f) * Vector3.ClampMagnitude(input, 1f);
            controller.SimpleMove(speed * direction);
            if (direction != Vector3.zero)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);
        }
        #endregion
    }
}
