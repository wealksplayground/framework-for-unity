using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;
using Framework = WealksPlayground.Components.Dialogue.Runtime;

namespace WealksPlayground.Components.Dialogue.Samples {
    /// <summary>Panel that shows the lines of any dialogue with a button for each option.</summary>
    public class ConversationPanel : MonoBehaviour {
        // Public properties
        public bool IsOpen => panel.activeSelf;

        // Editor variables
        [SerializeField]
        private GameObject panel;
        [SerializeField]
        private TMP_Text nameText;
        [SerializeField]
        private TMP_Text lineText;
        [SerializeField]
        private Button continueButton;
        [SerializeField]
        private Button[] optionButtons;

        // Private variables
        private readonly Framework.Dialogue dialogue = new Framework.Dialogue();
        private DialogueBase line;

        #region Unity methods
        private void Awake() {
            panel.SetActive(false);
        }

        private void OnEnable() {
            dialogue.OnDialogueStart += ShowLine;
            dialogue.OnDialogue += ShowLine;
            dialogue.OnDialogueEnd += Close;
        }

        private void OnDisable() {
            dialogue.OnDialogueStart -= ShowLine;
            dialogue.OnDialogue -= ShowLine;
            dialogue.OnDialogueEnd -= Close;
        }
        #endregion

        #region Public methods
        public void Open(DialogueBase root) {
            dialogue.StartDialogue(root);
        }

        public void Continue() {
            dialogue.Continue();
        }

        public void ChooseOption(int index) {
            if (line is DialogueChoice dialogueChoice)
                dialogue.Continue(dialogueChoice.Choices[index]);
        }
        #endregion

        #region Private methods
        private void ShowLine(DialogueBase newLine) {
            line = newLine;
            panel.SetActive(true);
            nameText.text = newLine.Actor != null ? newLine.Actor.Name : string.Empty;
            lineText.text = newLine.FreeText;

            var choices = newLine is DialogueChoice dialogueChoice ? dialogueChoice.Choices : new Choice[0];
            continueButton.gameObject.SetActive(choices.Length == 0);
            for (var i = 0; i < optionButtons.Length; i++) {
                optionButtons[i].gameObject.SetActive(i < choices.Length);
                if (i < choices.Length)
                    optionButtons[i].GetComponentInChildren<TMP_Text>().text = choices[i].FreeText;
            }
        }

        private void Close() {
            panel.SetActive(false);
        }
        #endregion
    }
}
