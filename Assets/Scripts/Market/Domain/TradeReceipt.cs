namespace MarketSystem.Domain
{
    public enum TradeType
    {
        Buy,
        Sell
    }

    public sealed class TradeReceipt
    {
        public static readonly TradeReceipt Empty = new TradeReceipt(
            TradeType.Buy,
            string.Empty,
            string.Empty,
            0,
            CurrencyAmount.Zero,
            CurrencyAmount.Zero);

        public TradeType Type { get; }
        public string ItemId { get; }
        public string DisplayName { get; }
        public int Quantity { get; }
        public CurrencyAmount MoneyChanged { get; }
        public CurrencyAmount BalanceAfterTrade { get; }

        public TradeReceipt(
            TradeType type,
            string itemId,
            string displayName,
            int quantity,
            CurrencyAmount moneyChanged,
            CurrencyAmount balanceAfterTrade)
        {
            Type = type;
            ItemId = itemId;
            DisplayName = displayName;
            Quantity = quantity;
            MoneyChanged = moneyChanged;
            BalanceAfterTrade = balanceAfterTrade;
        }
    }
}
