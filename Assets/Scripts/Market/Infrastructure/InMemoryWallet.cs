using System;
using MarketSystem.Application;
using MarketSystem.Domain;

namespace MarketSystem.Infrastructure
{
    public sealed class InMemoryWallet : IWallet
    {
        public event Action<CurrencyAmount> BalanceChanged = delegate { };

        public InMemoryWallet(CurrencyAmount startingBalance)
        {
            Balance = startingBalance;
        }

        public CurrencyAmount Balance { get; private set; }

        public bool CanSpend(CurrencyAmount amount)
        {
            return Balance >= amount;
        }

        public bool TrySpend(CurrencyAmount amount)
        {
            if (!CanSpend(amount))
            {
                return false;
            }

            Balance -= amount;
            BalanceChanged?.Invoke(Balance);
            return true;
        }

        public void Add(CurrencyAmount amount)
        {
            Balance += amount;
            BalanceChanged?.Invoke(Balance);
        }
    }
}
