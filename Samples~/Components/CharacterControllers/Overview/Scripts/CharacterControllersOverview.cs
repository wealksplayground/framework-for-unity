using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WealksPlayground.Architecture.Possession.Runtime;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>Possesses one of the four characters at a time and holds their inputs with the buttons.</summary>
    public class CharacterControllersOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 12;

        // Editor variables
        [SerializeField]
        private CharacterBase[] characters;
        [SerializeField]
        private int startIndex;
        [SerializeField]
        private float jumpTapTime;
        [SerializeField]
        private float jumpHoldTime;
        [SerializeField]
        private Button[] characterButtons;
        [SerializeField]
        private Color labelColor;
        [SerializeField]
        private Color selectedLabelColor;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly PossessionController controller = new PossessionController();
        private readonly Queue<string> messages = new Queue<string>();
        private CharacterBase character;
        private Coroutine jump;

        #region Unity methods
        private void Start() {
            foreach (var pawn in characters) {
                pawn.Jumped += () => Log($"{pawn.name}.OnJumped");
                pawn.CrouchAdvanced += progress => LogCrouch(pawn, progress);
            }

            Possess(startIndex);
        }

        private void Update() {
            stateText.text = $"Pawn: {character.name}\nIsGrounded: {character.IsGrounded}\nIsNearGround: {character.IsNearGround}\n" +
                $"NormalizedSpeed: {character.NormalizedSpeed:0.00}\nMovementMaxSpeed: {character.MovementMaxSpeed:0.0}";
        }
        #endregion

        #region Public methods
        public void Possess(int index) {
            character = characters[index];
            Log($"Possess({character.name})  →  {controller.Possess(character)}");

            // The buttons have the red sprite as the disabled one, so the one of the possessed character is red.
            for (var i = 0; i < characterButtons.Length; i++) {
                characterButtons[i].interactable = i != index;
                characterButtons[i].GetComponentInChildren<TMP_Text>().color = i != index ? labelColor : selectedLabelColor;
            }
        }

        public void ToggleSprint() {
            character.IsSprintHeld = !character.IsSprintHeld;
        }

        public void ToggleCrouch() {
            character.IsCrouchHeld = !character.IsCrouchHeld;
        }

        public void TapJump() {
            StartJump(jumpTapTime);
        }

        public void HoldJump() {
            StartJump(jumpHoldTime);
        }
        #endregion

        #region Private methods
        // A new press replaces the one that is still held, which would release it too soon.
        private void StartJump(float seconds) {
            if (jump != null)
                StopCoroutine(jump);
            jump = StartCoroutine(Jump(seconds));
        }

        // The longer the jump is held, the higher it goes.
        private IEnumerator Jump(float seconds) {
            var pawn = character;
            pawn.IsJumpHeld = true;
            yield return new WaitForSeconds(seconds);
            pawn.IsJumpHeld = false;
        }

        private void LogCrouch(CharacterBase pawn, float progress) {
            if (progress <= 0f || progress >= 1f)
                Log($"{pawn.name}.OnCrouching({progress:0})");
        }

        private void Log(string message) {
            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
