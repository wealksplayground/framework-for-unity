using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Framework = WealksPlayground.Architecture.ServiceFactory.Runtime;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Sells a can when the wallet can pay for it.</summary>
    public class VendingMachine : MonoBehaviour, IPointerClickHandler {
        // Editor variables
        [SerializeField]
        private int price;
        [SerializeField]
        private GameObject canPrefab;
        [SerializeField]
        private Transform dispenser;
        [SerializeField]
        private TMP_Text messageText;

        // Private variables
        private int soldCans;

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            if (!Framework.ServiceFactory.TryGet<IWalletService>(out var wallet))
                return;

            if (!wallet.TrySpend(price)) {
                messageText.text = $"{price - wallet.Balance} MORE";
                return;
            }

            messageText.text = "THANK YOU";
            Instantiate(canPrefab, dispenser.position + 0.35f * soldCans * dispenser.right, Quaternion.identity);
            soldCans++;
        }
        #endregion
    }
}
