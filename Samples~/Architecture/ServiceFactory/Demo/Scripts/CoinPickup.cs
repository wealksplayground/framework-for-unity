using UnityEngine;
using UnityEngine.EventSystems;
using Framework = WealksPlayground.Architecture.ServiceFactory.Runtime;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Coin that goes to the wallet when it is clicked.</summary>
    public class CoinPickup : MonoBehaviour, IPointerClickHandler {
        // Editor variables
        [SerializeField]
        private int amount;

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            if (!Framework.ServiceFactory.TryGet<IWalletService>(out var wallet))
                return;

            wallet.Add(amount);
            Destroy(gameObject);
        }
        #endregion
    }
}
