using System;
using System.Linq;
using WealksPlayground.Components.Dialogue.Runtime.Conversation;

namespace WealksPlayground.Components.Dialogue.Runtime {
    public class Dialogue {
        public event Action<DialogueBase> OnDialogueStart;
        public event Action OnDialogueEnd;
        public event Action<DialogueBase> OnDialogue;

        private DialogueBase current;

        public Dialogue() {
            current = null;
        }

        #region Public calls
        public void StartDialogue(DialogueBase root) {
            if (root is DialogueBranchRoot branchRoot) {
                root = branchRoot.Resolve();
                if (root == null) {
                    current = null;
                    OnDialogueEnd?.Invoke();
                    return;
                }
            }

            OnDialogueStart?.Invoke(root);
            current = root;
            EnterCurrent(false);
        }

        public void Continue(Choice choice) {
            if (current != null && current is DialogueChoice dialogueChoice && dialogueChoice.Choices.Contains(choice)) {
                choice.OnSelect();
                ChangeCurrentDialogue(choice.NextDialogue);
            }
        }

        public void Continue() {
            if (current != null && current is DialogueSimple dialogueSimple)
                ChangeCurrentDialogue(dialogueSimple.NextDialogue);
        }

        public void EndDialogue() {
            ChangeCurrentDialogue(null);
        }
        #endregion

        #region Private methods
        private void ChangeCurrentDialogue(DialogueBase next) {
            current?.OnExit();
            current = next;
            EnterCurrent(true);
        }

        // async void: a subdialogue loads its sibling file off the awaited path, while normal dialogues
        // complete synchronously because no await is reached.
        private async void EnterCurrent(bool raiseOnDialogue) {
            current?.OnEnter();

            if (current is DialogueSubdialogue subdialogue) {
                // Jump-and-end: the active dialogue finishes, then its target starts fresh with no return.
                OnDialogueEnd?.Invoke();
                var root = await subdialogue.LoadRootAsync();
                // Ending the dialogue or starting another one while the file loads cancels the jump.
                if (root != null && ReferenceEquals(current, subdialogue)) StartDialogue(root);
                return;
            }

            if (current == null) {
                OnDialogueEnd?.Invoke();
                return;
            }

            if (raiseOnDialogue) OnDialogue?.Invoke(current);
        }
        #endregion
    }
}
