using System;

namespace MarketSystem.Domain
{
    public readonly struct CurrencyAmount : IComparable<CurrencyAmount>, IEquatable<CurrencyAmount>
    {
        public static readonly CurrencyAmount Zero = new CurrencyAmount(0);

        public long Value { get; }

        public CurrencyAmount(long value)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Currency amount cannot be negative.");
            }

            Value = value;
        }

        public static CurrencyAmount From(long value)
        {
            return new CurrencyAmount(value);
        }

        public int CompareTo(CurrencyAmount other)
        {
            return Value.CompareTo(other.Value);
        }

        public bool Equals(CurrencyAmount other)
        {
            return Value == other.Value;
        }

        public override bool Equals(object obj)
        {
            return obj is CurrencyAmount other && Equals(other);
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override string ToString()
        {
            return Value.ToString();
        }

        public static CurrencyAmount operator +(CurrencyAmount left, CurrencyAmount right)
        {
            return new CurrencyAmount(checked(left.Value + right.Value));
        }

        public static CurrencyAmount operator -(CurrencyAmount left, CurrencyAmount right)
        {
            if (left.Value < right.Value)
            {
                throw new InvalidOperationException("Currency amount cannot become negative.");
            }

            return new CurrencyAmount(left.Value - right.Value);
        }

        public static bool operator >=(CurrencyAmount left, CurrencyAmount right)
        {
            return left.Value >= right.Value;
        }

        public static bool operator <=(CurrencyAmount left, CurrencyAmount right)
        {
            return left.Value <= right.Value;
        }

        public static bool operator >(CurrencyAmount left, CurrencyAmount right)
        {
            return left.Value > right.Value;
        }

        public static bool operator <(CurrencyAmount left, CurrencyAmount right)
        {
            return left.Value < right.Value;
        }
    }
}
