using System;
using Hotelium.Domain.Common;
using NUnit.Framework;

namespace Hotelium.Tests.Domain
{
    [TestFixture]
    public sealed class MoneyAndTimeTests
    {
        [Test]
        public void Money_AddAndSubtractMatchingCurrency_RoundsAwayFromZero()
        {
            var a = new Money(10.005m, "eur");
            var b = new Money(5.124m, "EUR");

            Assert.AreEqual("EUR", a.CurrencyCode);
            Assert.AreEqual(10.01m, a.Amount);
            Assert.AreEqual(15.13m, (a + b).Amount);
            Assert.AreEqual(4.89m, (a - b).Amount);
            Assert.AreEqual("€", a.GetSymbol());
        }

        [Test]
        public void Money_ArithmeticWithMismatchedCurrency_ThrowsInvalidOperationException()
        {
            var eur = Money.Of(100m, "EUR");
            var gbp = Money.Of(100m, "GBP");

            Assert.Throws<InvalidOperationException>(() => _ = eur + gbp);
            Assert.Throws<InvalidOperationException>(() => _ = eur - gbp);
            Assert.Throws<InvalidOperationException>(() => _ = eur < gbp);
            Assert.Throws<InvalidOperationException>(() => _ = eur.CompareTo(gbp));
            Assert.Throws<InvalidOperationException>(() => _ = eur.Clamp(gbp, Money.Of(200m, "EUR")));
        }

        [Test]
        public void Money_InvalidCurrencyCodeOrDivideByZero_Throws()
        {
            Assert.Throws<ArgumentException>(() => _ = new Money(1m, ""));
            Assert.Throws<ArgumentException>(() => _ = new Money(1m, "EU"));
            Assert.Throws<ArgumentException>(() => _ = new Money(1m, "E1R"));
            Assert.Throws<DivideByZeroException>(() => _ = Money.Of(10m, "EUR") / 0m);
        }

        [Test]
        public void GameDateAndTime_RoundTripTotalMinutes_MatchesCalendarMath()
        {
            GameDate day1 = GameDate.Day1;
            Assert.AreEqual(0, day1.DayIndex);
            Assert.AreEqual(1, day1.DayNumber);
            Assert.AreEqual(0, day1.DayOfWeek);
            Assert.IsFalse(day1.IsFridayOrSaturday);

            GameDate friday = day1.AddDays(4);
            Assert.IsTrue(friday.IsFridayOrSaturday);
            Assert.AreEqual(4, friday - day1);

            GameTime checkIn = GameTime.DefaultCheckIn;
            Assert.AreEqual(900, checkIn.MinuteOfDay);
            Assert.AreEqual("15:00", checkIn.ToString());

            long total = friday.CombineWith(checkIn);
            Assert.AreEqual(friday, GameDate.FromTotalGameMinutes(total));
            Assert.AreEqual(checkIn, GameTime.FromTotalGameMinutes(total));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new GameTime(1440));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new GameDate(-1));
        }
    }
}
