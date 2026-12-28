using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using WealksPlayground.Architecture.Possession.Runtime;

namespace WealksPlayground.Architecture.Possession.Samples {
    /// <summary>Changes the pawn of a controller and sends the input to whichever one it possesses.</summary>
    public class PossessionOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 16;

        // Editor variables
        [SerializeField]
        private VehiclePawn[] pawns;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly PossessionController controller = new PossessionController();
        private readonly Queue<string> messages = new Queue<string>();

        #region Unity methods
        private void OnEnable() {
            foreach (var pawn in pawns)
                pawn.Notified += Log;
        }

        private void Update() {
            var keyboard = Keyboard.current;
            var vehicle = controller.Pawn as VehiclePawn;
            if (vehicle != null && keyboard != null)
                vehicle.Drive(new Vector2(keyboard.dKey.value - keyboard.aKey.value, keyboard.wKey.value - keyboard.sKey.value));

            stateText.text = $"Pawn: {(vehicle != null ? vehicle.name : "none")}";
        }

        private void OnDisable() {
            foreach (var pawn in pawns)
                pawn.Notified -= Log;
        }
        #endregion

        #region Public methods
        public void Possess(int index) {
            var pawn = pawns[index];
            var isPossessed = controller.Possess(pawn);
            Log($"Possess({pawn.name})  →  {isPossessed}");
        }

        public void PossessNothing() {
            Log($"Possess(null)  →  {controller.Possess(null)}");
        }

        public void Unpossess() {
            controller.Unpossess();
            Log("Unpossess()");
        }
        #endregion

        #region Private methods
        private void Log(string message) {
            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
