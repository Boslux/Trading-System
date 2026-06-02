using System;

namespace MarketSystem.Domain
{
    public sealed class EconomySettings
    {
        public float BuyPriceMultiplier { get; }
        public float SellPriceMultiplier { get; }
        public float ScarcityPriceMultiplier { get; }
        public float OverstockDiscountMultiplier { get; }

        public EconomySettings(
            float buyPriceMultiplier = 1f,
            float sellPriceMultiplier = 0.5f,
            float scarcityPriceMultiplier = 0.25f,
            float overstockDiscountMultiplier = 0.2f)
        {
            BuyPriceMultiplier = EnsureNonNegative(buyPriceMultiplier, nameof(buyPriceMultiplier));
            SellPriceMultiplier = EnsureNonNegative(sellPriceMultiplier, nameof(sellPriceMultiplier));
            ScarcityPriceMultiplier = EnsureNonNegative(scarcityPriceMultiplier, nameof(scarcityPriceMultiplier));
            OverstockDiscountMultiplier = EnsureNonNegative(overstockDiscountMultiplier, nameof(overstockDiscountMultiplier));
        }

        private static float EnsureNonNegative(float value, string parameterName)
        {
            if (value < 0f)
            {
                throw new ArgumentOutOfRangeException(parameterName, "Economy setting cannot be negative.");
            }

            return value;
        }
    }
}
