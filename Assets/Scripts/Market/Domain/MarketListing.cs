using System;

namespace MarketSystem.Domain
{
    public sealed class MarketListing
    {
        public MarketItemDefinition Item { get; }
        public int Stock { get; private set; }
        public int TargetStock { get; }
        public bool HasInfiniteStock { get; }

        public MarketListing(MarketItemDefinition item, int stock, int targetStock = 10, bool hasInfiniteStock = false)
        {
            Item = item ?? throw new ArgumentNullException(nameof(item));

            if (stock < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(stock), "Stock cannot be negative.");
            }

            if (targetStock <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(targetStock), "Target stock must be greater than zero.");
            }

            Stock = stock;
            TargetStock = targetStock;
            HasInfiniteStock = hasInfiniteStock;
        }

        public bool HasEnoughStock(int quantity)
        {
            return HasInfiniteStock || Stock >= quantity;
        }

        public void IncreaseStock(int quantity)
        {
            EnsurePositiveQuantity(quantity);

            if (!HasInfiniteStock)
            {
                Stock = checked(Stock + quantity);
            }
        }

        public void DecreaseStock(int quantity)
        {
            EnsurePositiveQuantity(quantity);

            if (HasInfiniteStock)
            {
                return;
            }

            if (Stock < quantity)
            {
                throw new InvalidOperationException("Listing does not have enough stock.");
            }

            Stock -= quantity;
        }

        private static void EnsurePositiveQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
            }
        }
    }
}
