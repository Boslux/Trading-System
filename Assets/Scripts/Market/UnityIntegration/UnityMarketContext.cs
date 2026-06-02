using System;
using MarketSystem.Application;
using MarketSystem.Domain;
using MarketSystem.Infrastructure;
using UnityEngine;

namespace MarketSystem.UnityIntegration
{
    public sealed class UnityMarketContext : MonoBehaviour
    {
        [SerializeField] private MarketCatalogAsset catalogAsset;

        private IWallet wallet;
        private IInventory inventory;
        private IMarketCatalog catalog;
        private IPriceService priceService;
        private WalletService walletService;
        private TradeService tradeService;

        public event Action<CurrencyAmount> MoneyChanged = delegate { };
        public event Action InventoryChanged = delegate { };
        public event Action CatalogChanged = delegate { };
        public event Action<TradeReceipt> TradeCompleted = delegate { };
        public event Action<string> TradeFailed = delegate { };

        public CurrencyAmount Balance
        {
            get { return wallet != null ? wallet.Balance : CurrencyAmount.Zero; }
        }

        private void Awake()
        {
            Build();
        }

        public void Build()
        {
            if (catalogAsset == null)
            {
                throw new InvalidOperationException("Market catalog asset is not assigned.");
            }

            wallet = new InMemoryWallet(CurrencyAmount.From(catalogAsset.StartingMoney));
            inventory = new InMemoryInventory(catalogAsset.InventoryCapacity);
            catalog = new InMemoryMarketCatalog(catalogAsset.CreateListings());
            priceService = new DynamicPriceService(catalogAsset.CreateEconomySettings());
            walletService = new WalletService(wallet);
            tradeService = new TradeService(wallet, inventory, catalog, priceService);

            wallet.BalanceChanged += balance => MoneyChanged?.Invoke(balance);
            inventory.InventoryChanged += () => InventoryChanged?.Invoke();
            catalog.CatalogChanged += () => CatalogChanged?.Invoke();
            tradeService.TradeCompleted += receipt => TradeCompleted?.Invoke(receipt);
            tradeService.TradeRejected += error => TradeFailed?.Invoke(error);

            MoneyChanged?.Invoke(wallet.Balance);
            InventoryChanged?.Invoke();
            CatalogChanged?.Invoke();
        }

        public TradeResult Buy(string itemId, int quantity)
        {
            EnsureBuilt();
            return tradeService.Buy(itemId, quantity);
        }

        public TradeResult Sell(string itemId, int quantity)
        {
            EnsureBuilt();
            return tradeService.Sell(itemId, quantity);
        }

        public void AddMoney(long amount)
        {
            EnsureBuilt();
            walletService.AddMoney(amount);
        }

        public bool TrySpendMoney(long amount)
        {
            EnsureBuilt();
            return walletService.TrySpendMoney(amount);
        }

        public int GetInventoryQuantity(string itemId)
        {
            EnsureBuilt();
            return inventory.GetQuantity(itemId);
        }

        public CurrencyAmount GetBuyPrice(string itemId, int quantity)
        {
            EnsureBuilt();
            return catalog.TryGetListing(itemId, out var listing)
                ? priceService.GetBuyPrice(listing, Math.Max(1, quantity))
                : CurrencyAmount.Zero;
        }

        public CurrencyAmount GetSellPrice(string itemId, int quantity)
        {
            EnsureBuilt();
            return catalog.TryGetListing(itemId, out var listing)
                ? priceService.GetSellPrice(listing, Math.Max(1, quantity))
                : CurrencyAmount.Zero;
        }

        public string GetDisplayName(string itemId)
        {
            EnsureBuilt();
            return catalog.TryGetListing(itemId, out var listing) ? listing.Item.DisplayName : itemId;
        }

        public string GetStockText(string itemId)
        {
            EnsureBuilt();
            if (!catalog.TryGetListing(itemId, out var listing))
            {
                return "-";
            }

            return listing.HasInfiniteStock ? "Sonsuz" : listing.Stock.ToString();
        }

        private void EnsureBuilt()
        {
            if (tradeService == null)
            {
                Build();
            }
        }
    }
}
