using System;
using WealksPlayground.Architecture.ServiceFactory.Runtime.Interfaces;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Money of the player, for anything that gives it or spends it.</summary>
    public interface IWalletService : IService {
        event Action<int> BalanceChanged;
        int Balance { get; }
        void Add(int amount);
        bool TrySpend(int amount);
    }
}
