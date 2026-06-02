using System;
using System.Collections.Generic;
using MarketSystem.Domain;

namespace MarketSystem.Application
{
    public interface IWallet
    {
        event Action<CurrencyAmount> BalanceChanged;

        CurrencyAmount Balance { get; }
        bool CanSpend(CurrencyAmount amount);
        bool TrySpend(CurrencyAmount amount);
        void Add(CurrencyAmount amount);
    }

    public interface IInventory
    {
        event Action InventoryChanged;

        IReadOnlyCollection<InventoryEntry> Entries { get; }
        int GetQuantity(string itemId);
        bool CanAdd(MarketItemDefinition item, int quantity);
        bool TryAdd(MarketItemDefinition item, int quantity);
        bool TryRemove(string itemId, int quantity);
    }

    public interface IMarketCatalog
    {
        event Action CatalogChanged;

        IReadOnlyCollection<MarketListing> Listings { get; }
        bool TryGetListing(string itemId, out MarketListing listing);
        bool TryIncreaseStock(string itemId, int quantity);
        bool TryDecreaseStock(string itemId, int quantity);
    }

    public interface IPriceService
    {
        CurrencyAmount GetBuyPrice(MarketListing listing, int quantity);
        CurrencyAmount GetSellPrice(MarketListing listing, int quantity);
    }
}
