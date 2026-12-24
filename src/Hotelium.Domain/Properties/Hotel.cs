using System;
using Hotelium.Domain.Common;

namespace Hotelium.Domain.Properties
{
    /// <summary>
    /// Hotel aggregate root separating immutable imported baseline metadata (INV-14)
    /// from mutable local game progression and fail-state tracking.
    /// </summary>
    public sealed class Hotel
    {
        // Identity
        public HotelId Id { get; }
        public UnitExternalRef? ExternalRef { get; }

        // Read-only imported baseline (INV-14 — no PII/legal/banking fields exist)
        public string Name { get; }
        public string Description { get; }
        public AddressInfo Location { get; }
        public string TimeZone { get; }
        public string CurrencyCode { get; }
        public GameTime CheckInTime { get; }
        public GameTime CheckOutTime { get; }
        public bool IsTestProperty { get; }
        public DateTimeOffset ImportedAtUtc { get; }

        // Mutable local game extensions
        public ProgressionTier CurrentTier { get; private set; }
        public int ProfitableMonthsCount { get; private set; }
        public int ConsecutiveOverdraftDays { get; private set; }
        public bool IsBankrupt { get; private set; }
        public BankruptcyReason? BankruptcyCause { get; private set; }
        public int TurnedAwayTodayCount { get; private set; }
        public int TotalTurnedAwayCount { get; private set; }
        public long LastCandidateRefreshDay { get; private set; }
        public PropertyStartMode StartMode { get; private set; }
        public int PeakBookableRooms { get; private set; }
        public float PeakReputation { get; private set; }
        public decimal PeakRevPar { get; private set; }

        // Wave I challenge, insolvency ladder & crisis recovery state
        public DifficultyPreset Difficulty { get; private set; }
        public bool IsInsolvencyWarning { get; private set; }
        public int InsolvencyRecoveryDaysRemaining { get; private set; }
        public int CrisisRecoveryUntilDay { get; private set; }
        public decimal TotalRenovationSpend { get; private set; }

        public Hotel(
            HotelId id,
            UnitExternalRef? externalRef,
            string name,
            string description,
            AddressInfo location,
            string timeZone,
            string currencyCode,
            GameTime checkInTime,
            GameTime checkOutTime,
            bool isTestProperty,
            DateTimeOffset importedAtUtc,
            PropertyStartMode startMode = PropertyStartMode.EmptyGridWithStarterStub,
            DifficultyPreset difficulty = DifficultyPreset.Normal)
        {
            if (id.IsEmpty) throw new ArgumentException("HotelId cannot be empty.", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Hotel name cannot be empty.", nameof(name));
            if (location is null) throw new ArgumentNullException(nameof(location));

            Id = id;
            ExternalRef = externalRef;
            Name = name.Trim();
            Description = description ?? string.Empty;
            Location = location;
            TimeZone = string.IsNullOrWhiteSpace(timeZone) ? "UTC" : timeZone.Trim();
            CurrencyCode = Money.NormalizeCurrencyCode(currencyCode);
            CheckInTime = checkInTime;
            CheckOutTime = checkOutTime;
            IsTestProperty = isTestProperty;
            ImportedAtUtc = importedAtUtc;

            CurrentTier = ProgressionTier.Tier1Startup;
            StartMode = startMode;
            Difficulty = difficulty;
        }

        public static Hotel Rehydrate(
            HotelId id,
            UnitExternalRef? externalRef,
            string name,
            string description,
            AddressInfo location,
            string timeZone,
            string currencyCode,
            GameTime checkInTime,
            GameTime checkOutTime,
            bool isTestProperty,
            DateTimeOffset importedAtUtc,
            ProgressionTier currentTier,
            int profitableMonthsCount,
            int consecutiveOverdraftDays,
            bool isBankrupt,
            BankruptcyReason? bankruptcyCause,
            int turnedAwayTodayCount,
            int totalTurnedAwayCount,
            long lastCandidateRefreshDay,
            PropertyStartMode startMode,
            int peakBookableRooms = 0,
            float peakReputation = 0f,
            decimal peakRevPar = 0m,
            DifficultyPreset difficulty = DifficultyPreset.Normal,
            bool isInsolvencyWarning = false,
            int insolvencyRecoveryDaysRemaining = 0,
            int crisisRecoveryUntilDay = 0,
            decimal totalRenovationSpend = 0m)
        {
            var hotel = new Hotel(
                id,
                externalRef,
                name,
                description,
                location,
                timeZone,
                currencyCode,
                checkInTime,
                checkOutTime,
                isTestProperty,
                importedAtUtc,
                startMode,
                difficulty)
            {
                CurrentTier = currentTier,
                ProfitableMonthsCount = Math.Max(0, profitableMonthsCount),
                ConsecutiveOverdraftDays = Math.Max(0, consecutiveOverdraftDays),
                IsBankrupt = isBankrupt,
                BankruptcyCause = bankruptcyCause,
                TurnedAwayTodayCount = Math.Max(0, turnedAwayTodayCount),
                TotalTurnedAwayCount = Math.Max(0, totalTurnedAwayCount),
                LastCandidateRefreshDay = Math.Max(0, lastCandidateRefreshDay),
                PeakBookableRooms = Math.Max(0, peakBookableRooms),
                PeakReputation = Math.Max(0f, Math.Min(100f, peakReputation)),
                PeakRevPar = Math.Max(0m, peakRevPar),
                IsInsolvencyWarning = isInsolvencyWarning,
                InsolvencyRecoveryDaysRemaining = Math.Max(0, insolvencyRecoveryDaysRemaining),
                CrisisRecoveryUntilDay = Math.Max(0, crisisRecoveryUntilDay),
                TotalRenovationSpend = Math.Max(0m, totalRenovationSpend)
            };

            return hotel;
        }

        public void RecordTurnedAway()
        {
            TurnedAwayTodayCount++;
            TotalTurnedAwayCount++;
        }

        public void ResetDailyTurnedAway()
        {
            TurnedAwayTodayCount = 0;
        }

        public void UpdateOverdraftDays(decimal currentCash)
        {
            if (currentCash < 0m)
            {
                ConsecutiveOverdraftDays++;
            }
            else
            {
                ConsecutiveOverdraftDays = 0;
            }
        }

        public void TriggerBankruptcy(BankruptcyReason reason)
        {
            IsBankrupt = true;
            BankruptcyCause = reason;
        }

        public bool TryAdvanceTier(ProgressionTier newTier)
        {
            if ((int)newTier <= (int)CurrentTier)
            {
                return false;
            }

            CurrentTier = newTier;
            return true;
        }

        public void RecordProfitableMonth()
        {
            ProfitableMonthsCount++;
        }

        public void SetLastCandidateRefreshDay(long dayIndex)
        {
            if (dayIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dayIndex), dayIndex, "Day index cannot be negative.");
            }

            LastCandidateRefreshDay = dayIndex;
        }

        public void SetStartMode(PropertyStartMode startMode)
        {
            StartMode = startMode;
        }

        public void UpdatePeaks(int bookableRooms, float reputation, decimal revPar)
        {
            if (bookableRooms > PeakBookableRooms) PeakBookableRooms = bookableRooms;
            if (reputation > PeakReputation) PeakReputation = reputation;
            if (revPar > PeakRevPar) PeakRevPar = revPar;
        }

        public void SetDifficulty(DifficultyPreset difficulty)
        {
            Difficulty = difficulty;
        }

        public void SetInsolvencyState(bool warningActive, int daysRemaining)
        {
            IsInsolvencyWarning = warningActive;
            InsolvencyRecoveryDaysRemaining = warningActive ? Math.Max(0, daysRemaining) : 0;
        }

        public void ClearInsolvencyWarning()
        {
            IsInsolvencyWarning = false;
            InsolvencyRecoveryDaysRemaining = 0;
        }

        public void ActivateCrisisRecovery(int currentDayIndex, int dampingDays)
        {
            int target = Math.Max(0, currentDayIndex) + Math.Max(0, dampingDays);
            if (target > CrisisRecoveryUntilDay)
            {
                CrisisRecoveryUntilDay = target;
            }
        }

        public bool IsInCrisisRecovery(int currentDayIndex)
            => currentDayIndex < CrisisRecoveryUntilDay;

        public void AddRenovationSpend(decimal amount)
        {
            if (amount > 0m)
            {
                TotalRenovationSpend += amount;
            }
        }
    }
}
