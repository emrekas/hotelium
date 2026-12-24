using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 7: Stay satisfaction -> Reputation EMA -> Star Rating -> deterministic templated GuestReview,
    /// daily employee low-morale warning (Day 3) and resignation (Day 7), Progression Tier unlocks,
    /// overdraft warning, and both Bankruptcy triggers (INV-12, INV-13, FR-024, FR-036, FR-055, FR-061).
    /// </summary>
    public sealed class ReputationAndProgressionSystem : ISimulationSystem
    {
        public string Name => "ReputationAndProgression";

        public void Tick(SimulationContext context)
        {
            ProcessCompletedCheckOuts(context);

            var world = context.World;
            var cfg = context.Config;

            // Check hard overdraft limit every tick (fast single decimal compare — catches payroll/loan drops instantly).
            if (!world.Hotel.IsBankrupt && world.Ledger.CurrentBalance.Amount < cfg.OverdraftLimit)
            {
                world.Hotel.TriggerBankruptcy(BankruptcyReason.OverdraftLimitExceeded);
                context.Emit(new BankruptcyTriggeredEvent(
                    context.CurrentGameMinute,
                    BankruptcyReason.OverdraftLimitExceeded,
                    world.Ledger.CurrentBalance));
                return;
            }

            if (context.NightAuditTriggeredThisTick)
            {
                EvaluateEmployeeLowMorale(context);
                EvaluateOverdraftGracePeriod(context);
            }

            if (context.NightAuditTriggeredThisTick || context.MonthlyCycleTriggeredThisTick)
            {
                EvaluateProgressionTiers(context);
            }
        }

        private static void ProcessCompletedCheckOuts(SimulationContext context)
        {
            var pending = context.PendingCheckOuts;
            if (pending.Count == 0)
            {
                return;
            }

            var world = context.World;
            var cfg = context.Config;
            context.Navigation.EnsureCacheValid(world.FloorGrid);
            bool hasHkRoom = context.Navigation.HasConnectedHousekeepingRoom;
            bool hasStaffRoom = context.Navigation.HasConnectedStaffRoom;

            for (int i = 0; i < pending.Count; i++)
            {
                CompletedCheckOutRecord rec = pending[i];
                Guest? guest = world.GetGuest(rec.Reservation.GuestId);
                RoomType? roomType = world.GetRoomType(rec.Reservation.RoomTypeId);

                Domain.Building.PlacedRoom? placedRoom = rec.Unit.PlacedRoomId.HasValue
                    ? world.FloorGrid.GetRoomById(rec.Unit.PlacedRoomId.Value)
                    : null;
                RoomFurnitureBonuses furnitureBonuses = FurnitureBonusHelper.SumRoomBonuses(placedRoom, cfg);

                SatisfactionBreakdown breakdown = ComputeSatisfactionBreakdown(
                    cfg,
                    rec.Reservation,
                    rec.Stay,
                    guest,
                    rec.Unit,
                    roomType,
                    rec.Receptionist,
                    hasHkRoom,
                    hasStaffRoom,
                    furnitureBonuses);

                rec.Stay.CompleteCheckOut(context.CurrentGameMinute, breakdown, cfg.SatisfactionWeights);
                float stayScore = rec.Stay.FinalSatisfactionScore ?? 50f;

                world.Reputation.ApplyStayScore(stayScore, cfg.ReputationEmaNewWeight);
                if (world.Reputation.Score > world.Hotel.PeakReputation)
                {
                    world.Hotel.UpdatePeaks(world.CountBookableUnits(), world.Reputation.Score, world.Hotel.PeakRevPar);
                }

                GuestSegment segment = guest?.Segment ?? GuestSegment.Tourist;
                GuestReview review = BuildTemplatedReview(
                    context.NextReviewId(),
                    rec.Reservation.Id,
                    context.CurrentDay,
                    segment,
                    stayScore,
                    breakdown);
                world.Reputation.AddReview(review);

                context.Emit(new GuestCheckedOutEvent(
                    context.CurrentGameMinute,
                    rec.Reservation.Id,
                    rec.Stay.Id,
                    rec.Unit.Id,
                    stayScore,
                    guest?.DisplayName,
                    rec.Unit.UnitNumber));
            }
        }

        private static SatisfactionBreakdown ComputeSatisfactionBreakdown(
            BalanceConfig cfg,
            Reservation reservation,
            Stay stay,
            Guest? guest,
            Unit unit,
            RoomType? roomType,
            Employee? receptionist,
            bool hasHkRoom,
            bool hasStaffRoom,
            RoomFurnitureBonuses furnitureBonuses)
        {
            // Cleanliness (30%)
            float cleanliness = stay.ConditionAtCheckIn == UnitCondition.Clean
                ? 92f
                : (stay.ConditionAtCheckIn == UnitCondition.CleanToBeInspected ? 75f : 30f);
            if (stay.ExperiencedUnreadyRoomDelay)
            {
                cleanliness -= 15f;
            }

            // Room Quality & Maintenance (20%) — boosted by installed guest room furniture
            float baseQuality = roomType?.BaseQuality ?? 55f;
            float expectation = guest?.ServiceExpectation ?? 0.55f;
            float quality = baseQuality + 15f - ((expectation - 0.5f) * 20f)
                            + furnitureBonuses.ComfortBonus + (furnitureBonuses.PrestigeBonus * 0.5f);
            if (unit.Maintenance == MaintenanceState.OutOfService) quality -= 20f;
            if (unit.Maintenance == MaintenanceState.OutOfOrder) quality -= 40f;
            if (unit.WearLevel > 40f) quality -= 10f;

            // Check-in Speed & Service (20%)
            int skill = receptionist?.Skill ?? 50;
            float checkInService = 100f - (stay.CheckInWaitMinutes * 1.5f) + ((skill - 50) * 0.3f);

            // Value for Money (20% — GDD §6), fair price scales with furniture RateBonusPct
            float fairPriceMult = 1.0f;
            if (guest != null)
            {
                for (int i = 0; i < cfg.GuestSegments.Count; i++)
                {
                    if (cfg.GuestSegments[i].Segment == guest.Segment)
                    {
                        fairPriceMult = cfg.GuestSegments[i].FairPriceMultiplier;
                        break;
                    }
                }
            }

            decimal fairPrice = (roomType?.BaseNightlyPrice.Amount ?? reservation.LockedNightlyRate.Amount) *
                                (decimal)fairPriceMult *
                                (1m + ((decimal)furnitureBonuses.RateBonusPct / 100m));
            if (fairPrice <= 0m) fairPrice = 1m;
            decimal ratio = reservation.LockedNightlyRate.Amount / fairPrice;
            float valueForMoney = 80f - ((float)(ratio - 1.0m) * 80f);
            if (ratio > 1.25m) valueForMoney -= 8f;
            else if (ratio < 0.85m) valueForMoney += 6f;

            // Facilities (10%)
            float facilities = 70f + (hasHkRoom ? 15f : -20f) + (hasStaffRoom ? 15f : -15f);

            return new SatisfactionBreakdown(cleanliness, quality, checkInService, valueForMoney, facilities);
        }

        private static GuestReview BuildTemplatedReview(
            ReviewId reviewId,
            ReservationId reservationId,
            GameDate day,
            GuestSegment segment,
            float overallScore,
            SatisfactionBreakdown breakdown)
        {
            string bestFactor = GetHighestFactor(breakdown);
            string worstFactor = GetLowestFactor(breakdown);

            string headline;
            string templateKey;
            string body;

            if (overallScore >= 80f)
            {
                headline = "Great stay!";
                templateKey = "review.positive." + bestFactor;
                body = $"Loved the {FormatFactor(bestFactor)} during my stay. Would gladly return.";
            }
            else if (overallScore >= 55f)
            {
                headline = "Solid, with room to improve";
                templateKey = "review.mixed." + bestFactor + "." + worstFactor;
                body = $"Appreciated the {FormatFactor(bestFactor)}, though the {FormatFactor(worstFactor)} could be better.";
            }
            else
            {
                headline = "Disappointing experience";
                templateKey = "review.negative." + worstFactor;
                body = $"The {FormatFactor(worstFactor)} fell well below expectations during this visit.";
            }

            return new GuestReview(reviewId, reservationId, day, segment, overallScore, breakdown, headline, templateKey, body);
        }

        private static string GetHighestFactor(SatisfactionBreakdown b)
        {
            string best = "cleanliness";
            float val = b.Cleanliness;
            if (b.RoomQuality > val) { val = b.RoomQuality; best = "room_quality"; }
            if (b.CheckInService > val) { val = b.CheckInService; best = "service"; }
            if (b.ValueForMoney > val) { val = b.ValueForMoney; best = "value"; }
            if (b.Facilities > val) { best = "facilities"; }
            return best;
        }

        private static string GetLowestFactor(SatisfactionBreakdown b)
        {
            string worst = "cleanliness";
            float val = b.Cleanliness;
            if (b.RoomQuality < val) { val = b.RoomQuality; worst = "room_quality"; }
            if (b.CheckInService < val) { val = b.CheckInService; worst = "service"; }
            if (b.ValueForMoney < val) { val = b.ValueForMoney; worst = "value"; }
            if (b.Facilities < val) { worst = "facilities"; }
            return worst;
        }

        private static string FormatFactor(string key)
        {
            switch (key)
            {
                case "cleanliness": return "cleanliness";
                case "room_quality": return "room quality";
                case "service": return "check-in service";
                case "value": return "value for money";
                case "facilities": return "facilities";
                default: return "stay experience";
            }
        }

        private static void EvaluateEmployeeLowMorale(SimulationContext context)
        {
            var world = context.World;
            var cfg = context.Config;

            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee emp = world.SortedEmployees[i];
                if (emp.State == EmployeeState.Resigned)
                {
                    continue;
                }

                LowMoraleEvaluationOutcome outcome = emp.EvaluateDailyLowMorale(
                    cfg.ResignMoraleThreshold,
                    cfg.LowMoraleWarningDays,
                    cfg.LowMoraleResignDays);

                if (outcome == LowMoraleEvaluationOutcome.WarningIssued)
                {
                    context.Emit(new EmployeeLowMoraleWarningEvent(
                        context.CurrentGameMinute,
                        emp.Id,
                        emp.DisplayName,
                        emp.ConsecutiveLowMoraleDays));
                }
                else if (outcome == LowMoraleEvaluationOutcome.ShouldResign)
                {
                    EmployeeAiAndTaskSystem.ReleaseEmployeeTask(world, emp);
                    emp.Resign();
                    context.Emit(new EmployeeResignedEvent(
                        context.CurrentGameMinute,
                        emp.Id,
                        emp.DisplayName));
                }
            }
        }

        private static void EvaluateOverdraftGracePeriod(SimulationContext context)
        {
            var world = context.World;
            var cfg = context.Config;

            if (world.Hotel.IsBankrupt)
            {
                return;
            }

            bool wasInOverdraft = world.Hotel.ConsecutiveOverdraftDays > 0;
            world.Hotel.UpdateOverdraftDays(world.Ledger.CurrentBalance.Amount);
            bool isInOverdraft = world.Hotel.ConsecutiveOverdraftDays > 0;

            if (wasInOverdraft || isInOverdraft)
            {
                context.Emit(new OverdraftWarningChangedEvent(
                    context.CurrentGameMinute,
                    isInOverdraft,
                    world.Hotel.ConsecutiveOverdraftDays));
            }

            if (world.Hotel.ConsecutiveOverdraftDays >= cfg.OverdraftGraceDays && !HasEligibleLoan(world, cfg))
            {
                world.Hotel.TriggerBankruptcy(BankruptcyReason.GracePeriodExpired);
                context.Emit(new BankruptcyTriggeredEvent(
                    context.CurrentGameMinute,
                    BankruptcyReason.GracePeriodExpired,
                    world.Ledger.CurrentBalance));
            }
        }

        public static bool HasEligibleLoan(State.SimulationWorld world, BalanceConfig cfg)
        {
            if (world.CountUnpaidLoans() >= cfg.MaxConcurrentLoans)
            {
                return false;
            }

            List<LoanTierConfig> tiers = cfg.LoanTiers;
            for (int i = 0; i < tiers.Count; i++)
            {
                LoanTierConfig tier = tiers[i];
                if (world.HasUnpaidLoanOfTier(tier.Tier))
                {
                    continue;
                }

                if ((int)world.Hotel.CurrentTier >= (int)tier.RequiredProgressionTier &&
                    world.Reputation.Score >= tier.MinReputation &&
                    world.Hotel.ProfitableMonthsCount >= tier.MinProfitableMonths)
                {
                    return true;
                }
            }

            return false;
        }

        private static void EvaluateProgressionTiers(SimulationContext context)
        {
            var world = context.World;
            var cfg = context.Config;
            int bookableRooms = world.CountBookableUnits();
            decimal cash = world.Ledger.CurrentBalance.Amount;
            float rep = world.Reputation.Score;
            int profMonths = world.Hotel.ProfitableMonthsCount;

            for (int i = 0; i < cfg.ProgressionTiers.Count; i++)
            {
                ProgressionTierConfig tierCfg = cfg.ProgressionTiers[i];
                if ((int)tierCfg.Tier <= (int)world.Hotel.CurrentTier)
                {
                    continue;
                }

                if (bookableRooms >= tierCfg.MinBookableRooms &&
                    rep >= tierCfg.MinReputation &&
                    profMonths >= tierCfg.MinProfitableMonths &&
                    cash >= tierCfg.MinCash)
                {
                    if (world.Hotel.TryAdvanceTier(tierCfg.Tier))
                    {
                        for (int r = 0; r < world.SortedRoomTypes.Count; r++)
                        {
                            RoomType rt = world.SortedRoomTypes[r];
                            if (!rt.IsUnlocked && (int)rt.UnlockTier <= (int)tierCfg.Tier)
                            {
                                rt.Unlock();
                            }
                        }

                        context.Emit(new TierUnlockedEvent(context.CurrentGameMinute, tierCfg.Tier));
                    }
                }
            }
        }
    }
}
