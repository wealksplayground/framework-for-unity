using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Architecture.Possession.Runtime;

namespace WealksPlayground.Architecture.Possession.Samples {
    /// <summary>Reads the input once and sends it to the possessed pawn, whether it is the character or the car.</summary>
    public class PlayerComponent : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private WalkerPawn walker;
        [SerializeField]
        private CarPawn car;
        [SerializeField]
        private float enterDistance;
        [SerializeField]
        private Transform cameraTransform;
        [SerializeField]
        private TMP_Text promptText;

        // Private variables
        private readonly PossessionController controller = new PossessionController();
        private Vector3 cameraOffset;

        #region Unity methods
        private void Start() {
            controller.Possess(walker);
            cameraOffset = cameraTransform.position - walker.transform.position;
        }

        private void Update() {
            var keyboard = Keyboard.current;
            if (keyboard == null || controller.Pawn is not IMovablePawn pawn)
                return;

            pawn.Move(new Vector2(keyboard.dKey.value - keyboard.aKey.value, keyboard.wKey.value - keyboard.sKey.value));
            if (keyboard.eKey.wasPressedThisFrame)
                ToggleVehicle();
            UpdatePrompt();
        }

        private void LateUpdate() {
            if (controller.Pawn is IMovablePawn pawn)
                cameraTransform.position = Vector3.Lerp(cameraTransform.position, pawn.Transform.position + cameraOffset, 5f * Time.deltaTime);
        }
        #endregion

        #region Private methods
        private void ToggleVehicle() {
            if (ReferenceEquals(controller.Pawn, car)) {
                walker.transform.position = car.ExitPosition;
                controller.Possess(walker);
            } else if (IsCarNear())
                controller.Possess(car);
        }

        private void UpdatePrompt() {
            if (ReferenceEquals(controller.Pawn, car))
                promptText.text = "E  GET OUT";
            else
                promptText.text = IsCarNear() ? "E  GET IN" : "WALK TO THE CAR";
        }

        private bool IsCarNear() {
            return Vector3.Distance(walker.transform.position, car.transform.position) <= enterDistance;
        }
        #endregion
    }
}
