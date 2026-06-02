using System;
using MarketSystem.Domain;

namespace MarketSystem.Application
{
    public sealed class TradeService
    {
        private readonly IWallet wallet;
        private readonly IInventory inventory;
        private readonly IMarketCatalog catalog;
        private readonly IPriceService priceService;

        public event Action<TradeReceipt> TradeCompleted = delegate { };
        public event Action<string> TradeRejected = delegate { };

        public TradeService(
            IWallet wallet,
            IInventory inventory,
            IMarketCatalog catalog,
            IPriceService priceService)
        {
            this.wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            this.inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            this.priceService = priceService ?? throw new ArgumentNullException(nameof(priceService));
        }

        public TradeResult Buy(string itemId, int quantity)
        {
            if (!ValidateRequest(itemId, quantity, out var listing, out var failure))
            {
                return Reject(failure);
            }

            if (!listing.Item.IsTradable)
            {
                return Reject("Bu urun ticarete kapali.");
            }

            if (!listing.HasEnoughStock(quantity))
            {
                return Reject("Markette yeterli stok yok.");
            }

            if (!inventory.CanAdd(listing.Item, quantity))
            {
                return Reject("Envanterde yeterli yer yok.");
            }

            var price = priceService.GetBuyPrice(listing, quantity);
            if (!wallet.CanSpend(price))
            {
                return Reject("Yeterli para yok.");
            }

            if (!wallet.TrySpend(price))
            {
                return Reject("Para dusulemedi.");
            }

            if (!catalog.TryDecreaseStock(itemId, quantity))
            {
                wallet.Add(price);
                return Reject("Stok guncellenemedi.");
            }

            if (!inventory.TryAdd(listing.Item, quantity))
            {
                catalog.TryIncreaseStock(itemId, quantity);
                wallet.Add(price);
                return Reject("Envanter guncellenemedi.");
            }

            return Complete(TradeType.Buy, listing, quantity, price);
        }

        public TradeResult Sell(string itemId, int quantity)
        {
            if (!ValidateRequest(itemId, quantity, out var listing, out var failure))
            {
                return Reject(failure);
            }

            if (!listing.Item.IsTradable)
            {
                return Reject("Bu urun ticarete kapali.");
            }

            if (inventory.GetQuantity(itemId) < quantity)
            {
                return Reject("Envanterde yeterli urun yok.");
            }

            var revenue = priceService.GetSellPrice(listing, quantity);
            if (!inventory.TryRemove(itemId, quantity))
            {
                return Reject("Urun envanterden cikarilamadi.");
            }

            if (!catalog.TryIncreaseStock(itemId, quantity))
            {
                inventory.TryAdd(listing.Item, quantity);
                return Reject("Market stogu guncellenemedi.");
            }

            wallet.Add(revenue);
            return Complete(TradeType.Sell, listing, quantity, revenue);
        }

        private bool ValidateRequest(string itemId, int quantity, out MarketListing listing, out string failure)
        {
            listing = null;
            failure = string.Empty;

            if (string.IsNullOrWhiteSpace(itemId))
            {
                failure = "Urun id bos olamaz.";
                return false;
            }

            if (quantity <= 0)
            {
                failure = "Adet sifirdan buyuk olmali.";
                return false;
            }

            if (!catalog.TryGetListing(itemId, out listing))
            {
                failure = "Urun markette bulunamadi.";
                return false;
            }

            return true;
        }

        private TradeResult Complete(TradeType type, MarketListing listing, int quantity, CurrencyAmount moneyChanged)
        {
            var receipt = new TradeReceipt(
                type,
                listing.Item.Id,
                listing.Item.DisplayName,
                quantity,
                moneyChanged,
                wallet.Balance);

            TradeCompleted?.Invoke(receipt);
            return TradeResult.Success(receipt);
        }

        private TradeResult Reject(string error)
        {
            TradeRejected?.Invoke(error);
            return TradeResult.Failure(error);
        }
    }
}
