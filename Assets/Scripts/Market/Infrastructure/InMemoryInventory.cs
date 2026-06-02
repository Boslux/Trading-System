using System;
using System.Collections.Generic;
using System.Linq;
using MarketSystem.Application;
using MarketSystem.Domain;

namespace MarketSystem.Infrastructure
{
    public sealed class InMemoryInventory : IInventory
    {
        private readonly Dictionary<string, InventoryEntry> entries = new Dictionary<string, InventoryEntry>();
        private readonly int maxUniqueItems;

        public event Action InventoryChanged = delegate { };

        public InMemoryInventory(int maxUniqueItems = 24)
        {
            if (maxUniqueItems <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxUniqueItems), "Inventory capacity must be greater than zero.");
            }

            this.maxUniqueItems = maxUniqueItems;
        }

        public IReadOnlyCollection<InventoryEntry> Entries
        {
            get { return entries.Values.ToArray(); }
        }

        public int GetQuantity(string itemId)
        {
            return entries.TryGetValue(itemId, out var entry) ? entry.Quantity : 0;
        }

        public bool CanAdd(MarketItemDefinition item, int quantity)
        {
            EnsureItem(item);
            EnsurePositiveQuantity(quantity);

            if (!entries.ContainsKey(item.Id) && entries.Count >= maxUniqueItems)
            {
                return false;
            }

            return GetQuantity(item.Id) + quantity <= item.MaxStack;
        }

        public bool TryAdd(MarketItemDefinition item, int quantity)
        {
            if (!CanAdd(item, quantity))
            {
                return false;
            }

            var currentQuantity = GetQuantity(item.Id);
            entries[item.Id] = new InventoryEntry(item.Id, item.DisplayName, currentQuantity + quantity);
            InventoryChanged?.Invoke();
            return true;
        }

        public bool TryRemove(string itemId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId) || quantity <= 0)
            {
                return false;
            }

            if (!entries.TryGetValue(itemId, out var entry) || entry.Quantity < quantity)
            {
                return false;
            }

            var nextQuantity = entry.Quantity - quantity;
            if (nextQuantity == 0)
            {
                entries.Remove(itemId);
            }
            else
            {
                entries[itemId] = new InventoryEntry(entry.ItemId, entry.DisplayName, nextQuantity);
            }

            InventoryChanged?.Invoke();
            return true;
        }

        private static void EnsureItem(MarketItemDefinition item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }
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
