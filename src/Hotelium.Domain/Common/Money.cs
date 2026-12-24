using System;
using System.Globalization;

namespace Hotelium.Domain.Common
{
    /// <summary>
    /// Currency-guarded monetary value rounded to 2 decimal places (AwayFromZero).
    /// Enforces INV-03 on all arithmetic and comparisons.
    /// </summary>
    public readonly struct Money : IEquatable<Money>, IComparable<Money>
    {
        public decimal Amount { get; }
        public string CurrencyCode { get; }

        public bool IsZero => Amount == 0m;
        public bool IsNegative => Amount < 0m;
        public bool IsPositive => Amount > 0m;

        public Money(decimal amount, string currencyCode)
        {
            CurrencyCode = NormalizeCurrencyCode(currencyCode);
            Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public static Money Zero(string currencyCode) => new Money(0m, currencyCode);

        public static Money Of(decimal amount, string currencyCode) => new Money(amount, currencyCode);

        public static string NormalizeCurrencyCode(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                throw new ArgumentException("Currency code cannot be null or whitespace.", nameof(currencyCode));
            }

            string normalized = currencyCode.Trim().ToUpperInvariant();
            if (normalized.Length != 3)
            {
                throw new ArgumentException($"Currency code '{currencyCode}' must be a 3-letter ISO 4217 code.", nameof(currencyCode));
            }

            for (int i = 0; i < normalized.Length; i++)
            {
                char c = normalized[i];
                if (c < 'A' || c > 'Z')
                {
                    throw new ArgumentException($"Currency code '{currencyCode}' must contain only ASCII letters.", nameof(currencyCode));
                }
            }

            return normalized;
        }

        public Money Negate() => new Money(-Amount, RequireInitializedCurrency());

        public Money Abs() => new Money(Math.Abs(Amount), RequireInitializedCurrency());

        public Money Clamp(Money min, Money max)
        {
            EnsureSameCurrency(min);
            EnsureSameCurrency(max);
            if (min.Amount > max.Amount)
            {
                throw new ArgumentException("Minimum money cannot exceed maximum money.");
            }

            if (Amount < min.Amount)
            {
                return min;
            }

            if (Amount > max.Amount)
            {
                return max;
            }

            return this;
        }

        public string GetSymbol()
        {
            string code = RequireInitializedCurrency();
            switch (code)
            {
                case "EUR": return "\u20AC";
                case "GBP": return "\u00A3";
                case "USD": return "$";
                case "CHF": return "CHF ";
                case "JPY": return "\u00A5";
                default: return code + " ";
            }
        }

        public void EnsureSameCurrency(Money other)
        {
            string left = RequireInitializedCurrency();
            string right = other.RequireInitializedCurrency();
            if (!string.Equals(left, right, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"INV-03 violation: cannot operate on mismatched currencies '{left}' and '{right}'.");
            }
        }

        public static Money operator +(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return new Money(left.Amount + right.Amount, left.CurrencyCode);
        }

        public static Money operator -(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return new Money(left.Amount - right.Amount, left.CurrencyCode);
        }

        public static Money operator -(Money value) => value.Negate();

        public static Money operator *(Money left, decimal factor)
            => new Money(left.Amount * factor, left.RequireInitializedCurrency());

        public static Money operator *(decimal factor, Money right)
            => new Money(right.Amount * factor, right.RequireInitializedCurrency());

        public static Money operator /(Money left, decimal divisor)
        {
            if (divisor == 0m)
            {
                throw new DivideByZeroException("Cannot divide Money by zero.");
            }

            return new Money(left.Amount / divisor, left.RequireInitializedCurrency());
        }

        public static bool operator <(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return left.Amount < right.Amount;
        }

        public static bool operator <=(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return left.Amount <= right.Amount;
        }

        public static bool operator >(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return left.Amount > right.Amount;
        }

        public static bool operator >=(Money left, Money right)
        {
            left.EnsureSameCurrency(right);
            return left.Amount >= right.Amount;
        }

        public static bool operator ==(Money left, Money right) => left.Equals(right);

        public static bool operator !=(Money left, Money right) => !left.Equals(right);

        public bool Equals(Money other)
        {
            return Amount == other.Amount &&
                   string.Equals(CurrencyCode ?? string.Empty, other.CurrencyCode ?? string.Empty, StringComparison.Ordinal);
        }

        public override bool Equals(object? obj) => obj is Money other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = Amount.GetHashCode();
                hash = (hash * 397) ^ StringComparer.Ordinal.GetHashCode(CurrencyCode ?? string.Empty);
                return hash;
            }
        }

        public int CompareTo(Money other)
        {
            EnsureSameCurrency(other);
            return Amount.CompareTo(other.Amount);
        }

        public override string ToString()
        {
            string code = CurrencyCode ?? "???";
            return string.Format(CultureInfo.InvariantCulture, "{0} {1:0.00}", code, Amount);
        }

        public string ToDisplayString()
        {
            string sign = Amount < 0m ? "-" : string.Empty;
            decimal abs = Math.Abs(Amount);
            return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2:N2}", sign, GetSymbol(), abs);
        }

        private string RequireInitializedCurrency()
        {
            if (string.IsNullOrEmpty(CurrencyCode))
            {
                throw new InvalidOperationException("Money value is uninitialized (missing CurrencyCode).");
            }

            return CurrencyCode;
        }
    }
}
