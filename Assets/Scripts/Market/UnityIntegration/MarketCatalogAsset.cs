using System;
using System.Collections.Generic;
using MarketSystem.Domain;
using UnityEngine;

namespace MarketSystem.UnityIntegration
{
    [CreateAssetMenu(menuName = "Market/Market Catalog", fileName = "MarketCatalog")]
    public sealed class MarketCatalogAsset : ScriptableObject
    {
        [SerializeField] private List<Entry> entries = new List<Entry>();
        [SerializeField] private long startingMoney = 250;
        [SerializeField] private int inventoryCapacity = 24;
        [SerializeField] private float buyPriceMultiplier = 1f;
        [SerializeField] private float sellPriceMultiplier = 0.5f;
        [SerializeField] private float scarcityPriceMultiplier = 0.25f;
        [SerializeField] private float overstockDiscountMultiplier = 0.2f;

        public long StartingMoney
        {
            get { return Math.Max(0, startingMoney); }
        }

        public int InventoryCapacity
        {
            get { return Math.Max(1, inventoryCapacity); }
        }

        public EconomySettings CreateEconomySettings()
        {
            return new EconomySettings(
                buyPriceMultiplier,
                sellPriceMultiplier,
                scarcityPriceMultiplier,
                overstockDiscountMultiplier);
        }

        public IReadOnlyList<MarketListing> CreateListings()
        {
            var listings = new List<MarketListing>();
            foreach (var entry in entries)
            {
                if (entry.Item == null)
                {
                    continue;
                }

                listings.Add(new MarketListing(
                    entry.Item.ToDefinition(),
                    Math.Max(0, entry.Stock),
                    Math.Max(1, entry.TargetStock),
                    entry.HasInfiniteStock));
            }

            return listings;
        }

        [Serializable]
        private sealed class Entry
        {
            [SerializeField] private MarketItemAsset item;
            [SerializeField] private int stock = 10;
            [SerializeField] private int targetStock = 10;
            [SerializeField] private bool hasInfiniteStock;

            public MarketItemAsset Item
            {
                get { return item; }
            }

            public int Stock
            {
                get { return stock; }
            }

            public int TargetStock
            {
                get { return targetStock; }
            }

            public bool HasInfiniteStock
            {
                get { return hasInfiniteStock; }
            }
        }
    }
}
