using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WealksPlayground.Components.Dialogue.Runtime;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;
using Framework = WealksPlayground.Components.Dialogue.Runtime;

namespace WealksPlayground.Components.Dialogue.Samples {
    /// <summary>Plays a dialogue that has every kind of line, option, branch, event and function.</summary>
    public class DialogueOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 13;

        // Editor variables
        [SerializeField]
        private DialogueComponent dialogueComponent;
        [SerializeField]
        private string dialogueName;
        [SerializeField]
        private GameObject[] coins;
        [SerializeField]
        private Light lamp;
        [SerializeField]
        private GameObject speechPanel;
        [SerializeField]
        private TMP_Text speechText;
        [SerializeField]
        private Button[] optionButtons;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private readonly Framework.Dialogue dialogue = new Framework.Dialogue();
        private DialogueBase root;
        private DialogueBase line;
        private int amount = 1;

        #region Unity methods
        private void OnEnable() {
            dialogue.OnDialogueStart += OnDialogueStart;
            dialogue.OnDialogue += OnDialogue;
            dialogue.OnDialogueEnd += OnDialogueEnd;
        }

        // The names are the ones that the file uses.
        private void Start() {
            dialogueComponent.Registry.RegisterFunction("Coins", _ => amount);
            dialogueComponent.Registry.RegisterEvent("GiveCoins", GiveCoins);
            dialogueComponent.Registry.RegisterEvent("SetLight", SetLight);
            ShowLine(null);
        }

        private void Update() {
            for (var i = 0; i < coins.Length; i++)
                coins[i].SetActive(i < amount);
            stateText.text = $"Loaded: {root != null}\nLine: {(line == null ? "none" : line.GetType().Name)}\n" +
                $"Actor: {line?.Actor?.Name}\nMood: {line?.Mood}\nCoins: {amount}";
        }

        private void OnDisable() {
            dialogue.OnDialogueStart -= OnDialogueStart;
            dialogue.OnDialogue -= OnDialogue;
            dialogue.OnDialogueEnd -= OnDialogueEnd;
        }
        #endregion

        #region Public methods
        public async void LoadDialogue() {
            root = await dialogueComponent.LoadDialogueAsync(dialogueName);
            if (this != null)
                Log($"LoadDialogueAsync({dialogueName})  →  {(root != null ? root.GetType().Name : "null")}");
        }

        public void StartDialogue() {
            if (root == null)
                Log("Load the dialogue first");
            else
                dialogue.StartDialogue(root);
        }

        // It only goes on when the line has no options.
        public void Continue() {
            dialogue.Continue();
        }

        public void ChooseOption(int index) {
            if (line is DialogueChoice dialogueChoice)
                dialogue.Continue(dialogueChoice.Choices[index]);
        }

        public void EndDialogue() {
            dialogue.EndDialogue();
        }

        public void ChangeCoins(int change) {
            amount = Mathf.Clamp(amount + change, 0, coins.Length);
        }
        #endregion

        #region Private methods
        private void GiveCoins(DialogueArguments arguments) {
            if (!arguments.TryGet<int>("amount", out var givenAmount))
                return;

            ChangeCoins(givenAmount);
            Log($"Event GiveCoins({givenAmount})");
        }

        private void SetLight(DialogueArguments arguments) {
            if (!arguments.TryGet<bool>("isOn", out var isOn))
                return;

            lamp.enabled = isOn;
            Log($"Event SetLight({isOn})");
        }

        private void OnDialogueStart(DialogueBase newLine) {
            Log("OnDialogueStart");
            ShowLine(newLine);
        }

        private void OnDialogue(DialogueBase newLine) {
            Log("OnDialogue");
            ShowLine(newLine);
        }

        private void OnDialogueEnd() {
            Log("OnDialogueEnd");
            ShowLine(null);
        }

        private void ShowLine(DialogueBase newLine) {
            line = newLine;
            speechPanel.SetActive(newLine != null);
            if (newLine == null)
                return;

            speechText.text = GetText(newLine.FreeText, newLine.Section, newLine.Label);
            var choices = newLine is DialogueChoice dialogueChoice ? dialogueChoice.Choices : new Choice[0];
            for (var i = 0; i < optionButtons.Length; i++) {
                optionButtons[i].gameObject.SetActive(i < choices.Length);
                if (i < choices.Length)
                    optionButtons[i].GetComponentInChildren<TMP_Text>().text = GetText(choices[i].FreeText, choices[i].Section, choices[i].Label);
            }
        }

        // A localized line only has the section and the label: the game translates them.
        private static string GetText(string freeText, string section, string label) {
            return string.IsNullOrEmpty(freeText) ? $"[{section}.{label}]" : freeText;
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
