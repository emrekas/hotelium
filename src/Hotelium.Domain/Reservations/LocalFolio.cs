using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Reservations
{
    public sealed class FolioLineItem
    {
        public Guid ItemId { get; }
        public FolioLineItemType Type { get; }
        public long PostedAtGameMinute { get; }
        public string Description { get; }
        public Money SignedAmount { get; }

        public FolioLineItem(
            Guid itemId,
            FolioLineItemType type,
            long postedAtGameMinute,
            string description,
            Money signedAmount)
        {
            ItemId = itemId == Guid.Empty ? Guid.NewGuid() : itemId;
            Type = type;
            PostedAtGameMinute = postedAtGameMinute;
            Description = description ?? string.Empty;
            SignedAmount = signedAmount;
        }
    }

    public sealed class LocalFolio
    {
        private readonly List<FolioLineItem> _items = new List<FolioLineItem>();

        public string CurrencyCode { get; }
        public IReadOnlyList<FolioLineItem> Items => _items;
        public Money TotalPosted { get; private set; }
        public Money TotalPaid { get; private set; }
        public Money Balance => TotalPosted - TotalPaid;
        public FolioStatus Status { get; private set; }

        public LocalFolio(string currencyCode)
        {
            CurrencyCode = Money.NormalizeCurrencyCode(currencyCode);
            TotalPosted = Money.Zero(CurrencyCode);
            TotalPaid = Money.Zero(CurrencyCode);
            Status = FolioStatus.Open;
        }

        public static LocalFolio Rehydrate(
            string currencyCode,
            IEnumerable<FolioLineItem> items,
            Money totalPaid,
            FolioStatus status)
        {
            if (items is null) throw new ArgumentNullException(nameof(items));

            var folio = new LocalFolio(currencyCode);
            Money expectedZero = Money.Zero(folio.CurrencyCode);
            totalPaid.EnsureSameCurrency(expectedZero);

            Money posted = expectedZero;
            foreach (FolioLineItem item in items)
            {
                item.SignedAmount.EnsureSameCurrency(expectedZero);
                folio._items.Add(item);
                posted += item.SignedAmount;
            }

            folio.TotalPosted = posted;
            folio.TotalPaid = totalPaid;
            folio.Status = status;
            return folio;
        }

        public FolioLineItem PostLineItem(
            FolioLineItemType type,
            long gameMinute,
            string description,
            Money signedAmount,
            Guid? itemId = null)
        {
            if (Status == FolioStatus.Closed)
            {
                throw new InvalidOperationException("Cannot post charges to a closed folio.");
            }

            signedAmount.EnsureSameCurrency(TotalPosted);
            var item = new FolioLineItem(itemId ?? Guid.NewGuid(), type, gameMinute, description, signedAmount);
            _items.Add(item);
            TotalPosted += signedAmount;
            return item;
        }

        public void RecordPayment(Money amount)
        {
            amount.EnsureSameCurrency(TotalPaid);
            if (amount.Amount < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount cannot be negative.");
            }

            TotalPaid += amount;
        }

        public void Close()
        {
            Status = FolioStatus.Closed;
        }
    }
}
