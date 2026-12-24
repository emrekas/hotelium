using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Economy
{
    public sealed class FinancialTransaction
    {
        public TransactionId Id { get; }
        public long GameMinute { get; }
        public GameDate BusinessDay { get; }
        public TransactionCategory Category { get; }
        public Money SignedAmount { get; }
        public string Description { get; }
        public Guid? ReferenceId { get; }

        public FinancialTransaction(
            TransactionId id,
            long gameMinute,
            GameDate businessDay,
            TransactionCategory category,
            Money signedAmount,
            string description,
            Guid? referenceId = null)
        {
            if (id.IsEmpty) throw new ArgumentException("TransactionId cannot be empty.", nameof(id));

            Id = id;
            GameMinute = gameMinute;
            BusinessDay = businessDay;
            Category = category;
            SignedAmount = signedAmount;
            Description = description ?? string.Empty;
            ReferenceId = referenceId;
        }
    }
}
