using System;
using MarketSystem.Domain;

namespace MarketSystem.Application
{
    public sealed class DynamicPriceService : IPriceService
    {
        private readonly EconomySettings settings;

        public DynamicPriceService(EconomySettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public CurrencyAmount GetBuyPrice(MarketListing listing, int quantity)
        {
            EnsureValid(listing, quantity);

            var scarcityRatio = listing.HasInfiniteStock
                ? 0f
                : Math.Max(0f, (listing.TargetStock - listing.Stock) / (float)listing.TargetStock);

            var multiplier = settings.BuyPriceMultiplier + (scarcityRatio * settings.ScarcityPriceMultiplier);
            return Multiply(listing.Item.BaseBuyPrice, quantity, multiplier);
        }

        public CurrencyAmount GetSellPrice(MarketListing listing, int quantity)
        {
            EnsureValid(listing, quantity);

            var overstockRatio = listing.HasInfiniteStock
                ? 0f
                : Math.Max(0f, (listing.Stock - listing.TargetStock) / (float)listing.TargetStock);

            var discount = overstockRatio * settings.OverstockDiscountMultiplier;
            var multiplier = Math.Max(0f, settings.SellPriceMultiplier - discount);
            return Multiply(listing.Item.BaseSellPrice, quantity, multiplier);
        }

        private static CurrencyAmount Multiply(CurrencyAmount basePrice, int quantity, float multiplier)
        {
            if (basePrice.Value == 0)
            {
                return CurrencyAmount.Zero;
            }

            var total = basePrice.Value * quantity * multiplier;
            return CurrencyAmount.From(Math.Max(1L, (long)Math.Round(total, MidpointRounding.AwayFromZero)));
        }

        private static void EnsureValid(MarketListing listing, int quantity)
        {
            if (listing == null)
            {
                throw new ArgumentNullException(nameof(listing));
            }

            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
            }
        }
    }
}
