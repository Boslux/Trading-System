namespace MarketSystem.Domain
{
    public sealed class TradeResult
    {
        public bool IsSuccess { get; }
        public string Error { get; }
        public TradeReceipt Receipt { get; }

        private TradeResult(bool isSuccess, string error, TradeReceipt receipt)
        {
            IsSuccess = isSuccess;
            Error = error;
            Receipt = receipt;
        }

        public static TradeResult Success(TradeReceipt receipt)
        {
            return new TradeResult(true, string.Empty, receipt);
        }

        public static TradeResult Failure(string error)
        {
            return new TradeResult(false, error, TradeReceipt.Empty);
        }
    }
}
