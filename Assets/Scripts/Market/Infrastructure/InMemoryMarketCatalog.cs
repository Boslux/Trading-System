using System;
using System.Collections.Generic;
using System.Linq;
using MarketSystem.Application;
using MarketSystem.Domain;

namespace MarketSystem.Infrastructure
{
    public sealed class InMemoryMarketCatalog : IMarketCatalog
    {
        private readonly Dictionary<string, MarketListing> listings;

        public event Action CatalogChanged = delegate { };

        public InMemoryMarketCatalog(IEnumerable<MarketListing> listings)
        {
            if (listings == null)
            {
                throw new ArgumentNullException(nameof(listings));
            }

            this.listings = listings.ToDictionary(listing => listing.Item.Id, listing => listing);
        }

        public IReadOnlyCollection<MarketListing> Listings
        {
            get { return listings.Values.ToArray(); }
        }

        public bool TryGetListing(string itemId, out MarketListing listing)
        {
            return listings.TryGetValue(itemId, out listing);
        }

        public bool TryIncreaseStock(string itemId, int quantity)
        {
            if (!TryGetListing(itemId, out var listing) || quantity <= 0)
            {
                return false;
            }

            listing.IncreaseStock(quantity);
            CatalogChanged?.Invoke();
            return true;
        }

        public bool TryDecreaseStock(string itemId, int quantity)
        {
            if (!TryGetListing(itemId, out var listing) || quantity <= 0 || !listing.HasEnoughStock(quantity))
            {
                return false;
            }

            listing.DecreaseStock(quantity);
            CatalogChanged?.Invoke();
            return true;
        }
    }
}
