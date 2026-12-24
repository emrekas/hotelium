using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Economy
{
    /// <summary>
    /// Append-only financial ledger aggregate root enforcing INV-02 (CurrentBalance == sum(Transactions))
    /// and INV-03 (single matching currency).
    /// </summary>
    public sealed class Ledger
    {
        private readonly List<FinancialTransaction> _transactions = new List<FinancialTransaction>();
        private readonly List<DailyFinancialSnapshot> _dailySnapshots = new List<DailyFinancialSnapshot>();

        public string CurrencyCode { get; }
        public Money CurrentBalance { get; private set; }
        public IReadOnlyList<FinancialTransaction> Transactions => _transactions;
        public IReadOnlyList<DailyFinancialSnapshot> DailySnapshots => _dailySnapshots;

        public Ledger(string currencyCode)
        {
            CurrencyCode = Money.NormalizeCurrencyCode(currencyCode);
            CurrentBalance = Money.Zero(CurrencyCode);
        }

        public FinancialTransaction Append(
            long gameMinute,
            GameDate businessDay,
            TransactionCategory category,
            Money signedAmount,
            string description,
            Guid? referenceId = null,
            TransactionId? explicitId = null)
        {
            signedAmount.EnsureSameCurrency(CurrentBalance);
            var tx = new FinancialTransaction(
                explicitId ?? TransactionId.New(),
                gameMinute,
                businessDay,
                category,
                signedAmount,
                description,
                referenceId);

            _transactions.Add(tx);
            CurrentBalance += signedAmount;
            return tx;
        }

        public void AddDailySnapshot(DailyFinancialSnapshot snapshot)
        {
            if (snapshot is null) throw new ArgumentNullException(nameof(snapshot));
            snapshot.EndingCash.EnsureSameCurrency(CurrentBalance);
            _dailySnapshots.Add(snapshot);
        }

        public Money ComputeTransactionSum()
        {
            Money sum = Money.Zero(CurrencyCode);
            for (int i = 0; i < _transactions.Count; i++)
            {
                sum += _transactions[i].SignedAmount;
            }

            return sum;
        }

        /// <summary>Verifies INV-02: CurrentBalance strictly equals sum of all immutable transactions.</summary>
        public bool VerifyIntegrity()
        {
            return CurrentBalance == ComputeTransactionSum();
        }

        public static Ledger Rehydrate(
            string currencyCode,
            IEnumerable<FinancialTransaction> transactions,
            IEnumerable<DailyFinancialSnapshot>? dailySnapshots = null)
        {
            if (transactions is null) throw new ArgumentNullException(nameof(transactions));

            var ledger = new Ledger(currencyCode);
            foreach (FinancialTransaction tx in transactions)
            {
                tx.SignedAmount.EnsureSameCurrency(ledger.CurrentBalance);
                ledger._transactions.Add(tx);
                ledger.CurrentBalance += tx.SignedAmount;
            }

            if (dailySnapshots != null)
            {
                foreach (DailyFinancialSnapshot snap in dailySnapshots)
                {
                    snap.EndingCash.EnsureSameCurrency(ledger.CurrentBalance);
                    ledger._dailySnapshots.Add(snap);
                }
            }

            return ledger;
        }
    }
}
