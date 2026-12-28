using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace WealksPlayground.Components.Dialogue.Samples {
    /// <summary>Merchant that starts the conversation with a click. The sold potions go to the table of the player.</summary>
    public class Merchant : MonoBehaviour, IPointerClickHandler {
        // Editor variables
        [SerializeField]
        private MerchantDialogue merchantDialogue;
        [SerializeField]
        private ConversationPanel conversationPanel;
        [SerializeField]
        private string dialogueName;
        [SerializeField]
        private GameObject[] potions;
        [SerializeField]
        private TMP_Text goldText;

        #region Unity methods
        private void OnEnable() {
            merchantDialogue.InventoryChanged += Refresh;
        }

        private void Start() {
            Refresh();
        }

        private void OnDisable() {
            merchantDialogue.InventoryChanged -= Refresh;
        }
        #endregion

        #region Public methods
        public async void OnPointerClick(PointerEventData eventData) {
            if (conversationPanel.IsOpen)
                return;

            var root = await merchantDialogue.LoadDialogueAsync(dialogueName);
            if (this != null && root != null)
                conversationPanel.Open(root);
        }
        #endregion

        #region Private methods
        private void Refresh() {
            goldText.text = $"GOLD  {merchantDialogue.Gold}";
            for (var i = 0; i < potions.Length; i++)
                potions[i].SetActive(i < merchantDialogue.Potions);
        }
        #endregion
    }
}
