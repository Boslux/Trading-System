using System;
using MarketSystem.Domain;

namespace MarketSystem.Application
{
    public sealed class WalletService
    {
        private readonly IWallet wallet;

        public WalletService(IWallet wallet)
        {
            this.wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
        }

        public CurrencyAmount Balance
        {
            get { return wallet.Balance; }
        }

        public void AddMoney(long amount)
        {
            wallet.Add(CurrencyAmount.From(amount));
        }

        public bool TrySpendMoney(long amount)
        {
            return wallet.TrySpend(CurrencyAmount.From(amount));
        }
    }
}
