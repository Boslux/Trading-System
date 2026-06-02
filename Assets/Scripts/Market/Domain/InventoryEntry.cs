using System;

namespace MarketSystem.Domain
{
    public readonly struct InventoryEntry
    {
        public string ItemId { get; }
        public string DisplayName { get; }
        public int Quantity { get; }

        public InventoryEntry(string itemId, string displayName, int quantity)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                throw new ArgumentException("Item id cannot be empty.", nameof(itemId));
            }

            if (quantity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative.");
            }

            ItemId = itemId;
            DisplayName = displayName ?? itemId;
            Quantity = quantity;
        }
    }
}
