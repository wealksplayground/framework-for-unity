using System;
using UnityEngine;
using Framework = WealksPlayground.Architecture.ServiceFactory.Runtime;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Keeps the balance in memory. Another version could keep it in a server without changing the shop.</summary>
    public class WalletService : MonoBehaviour, IWalletService {
        // Public properties
        public event Action<int> BalanceChanged;
        public int Balance { get; private set; }

        #region Unity methods
        private void Awake() {
            Framework.ServiceFactory.TryRegister<IWalletService>(this);
        }

        private void OnDestroy() {
            Framework.ServiceFactory.TryUnregister<IWalletService>(this);
        }
        #endregion

        #region Public methods
        public void Add(int amount) {
            Balance += amount;
            BalanceChanged?.Invoke(Balance);
        }

        public bool TrySpend(int amount) {
            if (Balance < amount)
                return false;

            Balance -= amount;
            BalanceChanged?.Invoke(Balance);
            return true;
        }
        #endregion
    }
}
