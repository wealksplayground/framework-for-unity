using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Architecture.ServiceFactory.Runtime;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Shows the balance on the HUD.</summary>
    public class WalletDisplay : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private TMP_Text balanceText;

        // Private variables
        private IWalletService wallet;

        #region Unity methods
        // The services register in Awake, so from Start all of them are available.
        private void Start() {
            if (!Framework.ServiceFactory.TryGet(out wallet))
                return;

            wallet.BalanceChanged += Refresh;
            Refresh(wallet.Balance);
        }

        private void OnDestroy() {
            if (wallet != null)
                wallet.BalanceChanged -= Refresh;
        }
        #endregion

        #region Private methods
        private void Refresh(int balance) {
            balanceText.text = $"COINS  {balance}";
        }
        #endregion
    }
}
