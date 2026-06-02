using System;

namespace MarketSystem.Domain
{
    public sealed class MarketItemDefinition
    {
        public string Id { get; }
        public string DisplayName { get; }
        public CurrencyAmount BaseBuyPrice { get; }
        public CurrencyAmount BaseSellPrice { get; }
        public int MaxStack { get; }
        public bool IsTradable { get; }

        public MarketItemDefinition(
            string id,
            string displayName,
            CurrencyAmount baseBuyPrice,
            CurrencyAmount baseSellPrice,
            int maxStack = 99,
            bool isTradable = true)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Item id cannot be empty.", nameof(id));
            }

            if (maxStack <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxStack), "Max stack must be greater than zero.");
            }

            Id = id;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
            BaseBuyPrice = baseBuyPrice;
            BaseSellPrice = baseSellPrice;
            MaxStack = maxStack;
            IsTradable = isTradable;
        }
    }
}
