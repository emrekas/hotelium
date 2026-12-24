using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Economy
{
    public sealed class Loan
    {
        public LoanId Id { get; }
        public LoanTier Tier { get; }
        public Money OriginalPrincipal { get; }
        public Money RemainingPrincipal { get; private set; }
        public decimal MonthlyInterestRate { get; }
        public int TermMonths { get; }
        public int RemainingMonths { get; private set; }
        public GameDate OriginatedOnDay { get; }
        public Money ScheduledMonthlyPrincipal { get; }
        public bool IsPaidOff => RemainingPrincipal.Amount <= 0m;

        public Loan(
            LoanId id,
            LoanTier tier,
            Money originalPrincipal,
            decimal monthlyInterestRate,
            int termMonths,
            GameDate originatedOnDay)
        {
            if (id.IsEmpty) throw new ArgumentException("LoanId cannot be empty.", nameof(id));
            if (originalPrincipal.Amount <= 0m) throw new ArgumentOutOfRangeException(nameof(originalPrincipal), "Principal must be > 0.");
            if (monthlyInterestRate < 0m) throw new ArgumentOutOfRangeException(nameof(monthlyInterestRate), "Interest rate cannot be negative.");
            if (termMonths < 1) throw new ArgumentOutOfRangeException(nameof(termMonths), "TermMonths must be >= 1.");

            Id = id;
            Tier = tier;
            OriginalPrincipal = originalPrincipal;
            RemainingPrincipal = originalPrincipal;
            MonthlyInterestRate = monthlyInterestRate;
            TermMonths = termMonths;
            RemainingMonths = termMonths;
            OriginatedOnDay = originatedOnDay;
            ScheduledMonthlyPrincipal = originalPrincipal / termMonths;
        }

        public static Loan Rehydrate(
            LoanId id,
            LoanTier tier,
            Money originalPrincipal,
            Money remainingPrincipal,
            decimal monthlyInterestRate,
            int termMonths,
            int remainingMonths,
            GameDate originatedOnDay,
            Money scheduledMonthlyPrincipal)
        {
            originalPrincipal.EnsureSameCurrency(remainingPrincipal);
            originalPrincipal.EnsureSameCurrency(scheduledMonthlyPrincipal);

            return new Loan(id, tier, originalPrincipal, monthlyInterestRate, termMonths, originatedOnDay)
            {
                RemainingPrincipal = remainingPrincipal.Amount < 0m
                    ? Money.Zero(originalPrincipal.CurrencyCode)
                    : remainingPrincipal,
                RemainingMonths = Math.Max(0, remainingMonths)
            };
        }

        public Money CalculateMonthlyInterest()
        {
            if (IsPaidOff)
            {
                return Money.Zero(OriginalPrincipal.CurrencyCode);
            }

            return RemainingPrincipal * MonthlyInterestRate;
        }

        public Money CalculateScheduledPrincipalPayment()
        {
            if (IsPaidOff)
            {
                return Money.Zero(OriginalPrincipal.CurrencyCode);
            }

            if (RemainingMonths <= 1 || RemainingPrincipal <= ScheduledMonthlyPrincipal)
            {
                return RemainingPrincipal;
            }

            return ScheduledMonthlyPrincipal;
        }

        public DomainResult ApplyMonthlyInstallment(out Money principalPaid, out Money interestPaid)
        {
            if (IsPaidOff)
            {
                principalPaid = Money.Zero(OriginalPrincipal.CurrencyCode);
                interestPaid = Money.Zero(OriginalPrincipal.CurrencyCode);
                return DomainResult.Fail("LOAN_PAID_OFF", "Loan is already paid off.");
            }

            interestPaid = CalculateMonthlyInterest();
            principalPaid = CalculateScheduledPrincipalPayment();
            RemainingPrincipal -= principalPaid;
            if (RemainingMonths > 0)
            {
                RemainingMonths--;
            }

            if (RemainingPrincipal.Amount <= 0m)
            {
                RemainingPrincipal = Money.Zero(OriginalPrincipal.CurrencyCode);
                RemainingMonths = 0;
            }

            return DomainResult.Ok();
        }

        /// <summary>Enforces INV-09: early repayment cannot exceed RemainingPrincipal.</summary>
        public DomainResult ApplyEarlyRepayment(Money amount)
        {
            if (IsPaidOff)
            {
                return DomainResult.Fail("LOAN_PAID_OFF", "Loan is already paid off.");
            }

            amount.EnsureSameCurrency(RemainingPrincipal);
            if (amount.Amount <= 0m)
            {
                return DomainResult.Fail("REPAY_INVALID_AMOUNT", "Repayment amount must be greater than zero.");
            }

            if (amount > RemainingPrincipal)
            {
                return DomainResult.Fail(
                    "REPAY_EXCEEDS_PRINCIPAL",
                    $"Repayment {amount} exceeds remaining principal {RemainingPrincipal}.");
            }

            RemainingPrincipal -= amount;
            if (RemainingPrincipal.Amount <= 0m)
            {
                RemainingPrincipal = Money.Zero(OriginalPrincipal.CurrencyCode);
                RemainingMonths = 0;
            }

            return DomainResult.Ok();
        }
    }
}
