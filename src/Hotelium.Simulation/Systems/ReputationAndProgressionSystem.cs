using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Domain.World;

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

                EnsureBaselineStayEventsRecorded(
                    context.CurrentGameMinute,
                    cfg,
                    rec.Reservation,
                    rec.Stay,
                    guest,
                    rec.Unit,
                    roomType,
                    furnitureBonuses);

                int currentDayIdx = context.CurrentDay.DayIndex;
                int tierIndex = Math.Max(1, (int)world.Hotel.CurrentTier);
                bool inCrisisRecovery = world.Hotel.IsInCrisisRecovery(currentDayIdx);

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
                    furnitureBonuses,
                    currentDayIdx,
                    tierIndex,
                    inCrisisRecovery);

                rec.Stay.CompleteCheckOut(context.CurrentGameMinute, breakdown, cfg.SatisfactionWeights);
                float baseScore = rec.Stay.FinalSatisfactionScore ?? 50f;
                float incidentDelta = SumIncidentEventDeltas(rec.Reservation);

                float bonusDelta = 0f;
                if (world.FloorGrid.HasConnectedRoomOfCategory(RoomCategory.Restaurant)) bonusDelta += 4f;
                if (world.FloorGrid.HasConnectedRoomOfCategory(RoomCategory.Spa)) bonusDelta += 5f;
                if (world.Research.IsCompleted("amenity_vip_concierge")) bonusDelta += 8f;

                CountryDefinition activeCountry = CountryMarketCatalog.GetOrDefault(world.Empire.ActiveCountryCode);
                HotelConceptDefinition activeConcept = HotelConceptCatalog.Get(world.Empire.ActiveConcept);
                bonusDelta += activeConcept.SatisfactionBonus;

                // Apply country cleanliness expectation sensitivity (e.g., CH 1.25x, JP 1.35x).
                if (activeCountry.CleanlinessWeightMultiplier > 1.0f && breakdown.Cleanliness < 80f)
                {
                    float extraCleanPenalty = (80f - breakdown.Cleanliness) * (activeCountry.CleanlinessWeightMultiplier - 1.0f) * cfg.SatisfactionWeights.Cleanliness;
                    bonusDelta -= extraCleanPenalty;
                }

                float stayScore = Clamp0100(baseScore + incidentDelta + bonusDelta);

                float oldRep = world.Reputation.Score;
                float normalNewRep = world.Reputation.ApplyStayScore(stayScore, cfg.ReputationEmaNewWeight);
                float repDelta = normalNewRep - oldRep;

                int basePrestige = stayScore >= 90f ? 5
                                 : stayScore >= 80f ? 4
                                 : stayScore >= 65f ? 3
                                 : stayScore >= 45f ? 2 : 1;
                int prestigeAwarded = basePrestige;

                if (rec.Reservation.IsCritic)
                {
                    // Undercover critic reveals on checkout: 2x reputation shift + 3x PrestigePoints!
                    world.Reputation.ApplyDirectDelta(repDelta); // adds second copy of repDelta -> total 2x shift!
                    repDelta *= 2f;
                    prestigeAwarded = basePrestige * 3;
                    rec.Reservation.RevealCritic();
                    world.CriticVisitsToday++;
                    context.Emit(new CriticRevealedEvent(
                        context.CurrentGameMinute,
                        rec.Reservation.Id,
                        guest?.DisplayName ?? "Mystery Critic",
                        stayScore,
                        repDelta,
                        prestigeAwarded));
                }

                world.AddPrestigePoints(prestigeAwarded);
                world.CheckOutsToday++;
                world.MentorMissions.RecordCheckOut();
                world.SatisfactionSumToday += stayScore;
                world.SatisfactionCountToday++;

                // BigTipper trait leaves a 15% tip on happy checkouts.
                if (guest != null && guest.HasTrait(GuestTrait.BigTipper) && stayScore >= 75f)
                {
                    decimal tip = decimal.Round(rec.Reservation.LockedNightlyRate.Amount * 0.15m, 2, MidpointRounding.AwayFromZero);
                    if (tip > 0m)
                    {
                        EconomyAndAuditSystem.PostTransaction(
                            context,
                            TransactionCategory.AncillaryRevenue,
                            Money.Of(tip, world.Hotel.CurrencyCode),
                            $"Guest tip ({guest.DisplayName})",
                            rec.Reservation.Id.Value,
                            context.CurrentDay);
                    }
                }

                if (world.Reputation.Score > world.Hotel.PeakReputation)
                {
                    world.Hotel.UpdatePeaks(world.CountBookableUnits(), world.Reputation.Score, world.Hotel.PeakRevPar);
                }

                GuestSegment segment = guest?.Segment ?? GuestSegment.Tourist;
                GuestReview review = BuildTemplatedReview(
                    context.NextReviewId(),
                    rec.Reservation,
                    context.CurrentDay,
                    segment,
                    stayScore,
                    breakdown);
                world.Reputation.AddReview(review);

                for (int d = 0; d < review.PositiveDrivers.Count; d++)
                {
                    world.RecordDriverCount(world.PositiveDriverCountsToday, review.PositiveDrivers[d]);
                }
                for (int d = 0; d < review.NegativeDrivers.Count; d++)
                {
                    world.RecordDriverCount(world.NegativeDriverCountsToday, review.NegativeDrivers[d]);
                }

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
            RoomFurnitureBonuses furnitureBonuses,
            int currentDayIndex,
            int tierIndex,
            bool inCrisisRecovery)
        {
            // Wave I: Escalating star-tier unforgivingness + 7-day post-crisis damping
            float tierStrictness = 1.0f + ((tierIndex - 1) * 0.20f);
            float penaltyScale = inCrisisRecovery ? Math.Max(0.50f, tierStrictness * 0.50f) : tierStrictness;

            // Cleanliness (30%)
            float cleanliness = stay.ConditionAtCheckIn == UnitCondition.Clean
                ? 92f
                : (stay.ConditionAtCheckIn == UnitCondition.CleanToBeInspected ? 75f : 30f - ((penaltyScale - 1f) * 18f));
            if (stay.ExperiencedUnreadyRoomDelay)
            {
                cleanliness -= 15f * penaltyScale;
            }

            // Room Quality & Maintenance (20%) — boosted by installed guest room furniture & recent renovation
            float baseQuality = roomType?.BaseQuality ?? 55f;
            float expectation = guest?.ServiceExpectation ?? 0.55f;
            float renoBonus = currentDayIndex < unit.RenovatedUntilDay ? cfg.Challenge.RenovationQualityBonus : 0f;
            float quality = baseQuality + 15f - ((expectation - 0.5f) * 20f)
                            + furnitureBonuses.ComfortBonus + (furnitureBonuses.PrestigeBonus * 0.5f)
                            + renoBonus;
            if (unit.Maintenance == MaintenanceState.OutOfService) quality -= 20f * penaltyScale;
            if (unit.Maintenance == MaintenanceState.OutOfOrder) quality -= 40f * penaltyScale;
            if (unit.WearLevel > 40f) quality -= 10f * penaltyScale;

            // Check-in Speed & Service (20%)
            int skill = receptionist?.Skill ?? 50;
            float checkInService = 100f - (stay.CheckInWaitMinutes * 1.5f * penaltyScale) + ((skill - 50) * 0.3f);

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

            // Apply deterministic guest traits.
            if (guest != null && guest.Traits.Count > 0)
            {
                if (guest.HasTrait(GuestTrait.NeatFreak))
                {
                    cleanliness += stay.ConditionAtCheckIn == UnitCondition.Clean && !stay.ExperiencedUnreadyRoomDelay ? 5f : -10f;
                }
                if (guest.HasTrait(GuestTrait.ValueHunter))
                {
                    valueForMoney = 80f + ((valueForMoney - 80f) * 1.3f);
                }
                if (guest.HasTrait(GuestTrait.Patient) && stay.CheckInWaitMinutes > 0)
                {
                    float waitPenalty = stay.CheckInWaitMinutes * 1.5f;
                    checkInService += waitPenalty * 0.5f;
                }
                if (guest.HasTrait(GuestTrait.EarlyRiser) && stay.CheckInWaitMinutes <= 5)
                {
                    checkInService += 3f;
                }
                if (guest.HasTrait(GuestTrait.LightSleeper) && HasNoiseEvent(reservation))
                {
                    quality -= 10f;
                }
            }

            return new SatisfactionBreakdown(cleanliness, quality, checkInService, valueForMoney, facilities);
        }

        private static bool HasNoiseEvent(Reservation res)
        {
            for (int i = 0; i < res.StayEvents.Count; i++)
            {
                if (res.StayEvents[i].Detail.IndexOf("Noise", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static void EnsureBaselineStayEventsRecorded(
            long gameMinute,
            BalanceConfig cfg,
            Reservation res,
            Stay stay,
            Guest? guest,
            Unit unit,
            RoomType? roomType,
            RoomFurnitureBonuses fb)
        {
            if (!res.HasStayEvent(StayEventCode.FastCheckIn) && !res.HasStayEvent(StayEventCode.SlowCheckIn))
            {
                if (stay.CheckInWaitMinutes <= 5)
                {
                    res.RecordStayEvent(gameMinute, StayEventCode.FastCheckIn, 6f, $"{stay.CheckInWaitMinutes}m wait");
                }
                else if (stay.CheckInWaitMinutes >= 15)
                {
                    res.RecordStayEvent(gameMinute, StayEventCode.SlowCheckIn, -10f, $"{stay.CheckInWaitMinutes}m wait");
                }
            }

            if (!res.HasStayEvent(StayEventCode.SpotlessRoom) && !res.HasStayEvent(StayEventCode.DirtyRoom))
            {
                if (stay.ConditionAtCheckIn == UnitCondition.Clean && !stay.ExperiencedUnreadyRoomDelay)
                {
                    res.RecordStayEvent(gameMinute, StayEventCode.SpotlessRoom, 8f, $"Room {unit.UnitNumber}");
                }
                else
                {
                    res.RecordStayEvent(gameMinute, StayEventCode.DirtyRoom, -14f, $"Room {unit.UnitNumber}");
                }
            }

            if (!res.HasStayEvent(StayEventCode.UpgradedFurniture) && (fb.ComfortBonus > 0f || fb.PrestigeBonus > 0f))
            {
                res.RecordStayEvent(gameMinute, StayEventCode.UpgradedFurniture, 8f, $"Room {unit.UnitNumber}");
            }

            if (!res.HasStayEvent(StayEventCode.RoomBroken) && unit.Maintenance != MaintenanceState.None)
            {
                res.RecordStayEvent(gameMinute, StayEventCode.RoomBroken, -15f, unit.Maintenance.ToString());
            }

            if (!res.HasStayEvent(StayEventCode.GreatPrice) && !res.HasStayEvent(StayEventCode.Overpriced))
            {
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

                decimal fairPrice = (roomType?.BaseNightlyPrice.Amount ?? res.LockedNightlyRate.Amount) *
                                    (decimal)fairPriceMult *
                                    (1m + ((decimal)fb.RateBonusPct / 100m));
                if (fairPrice > 0m)
                {
                    decimal ratio = res.LockedNightlyRate.Amount / fairPrice;
                    if (ratio <= 0.90m)
                    {
                        res.RecordStayEvent(gameMinute, StayEventCode.GreatPrice, 8f, $"{ratio * 100m:0}% of fair rate");
                    }
                    else if (ratio >= 1.20m)
                    {
                        res.RecordStayEvent(gameMinute, StayEventCode.Overpriced, -10f, $"{ratio * 100m:0}% of fair rate");
                    }
                }
            }
        }

        private static float SumIncidentEventDeltas(Reservation res)
        {
            float sum = 0f;
            for (int i = 0; i < res.StayEvents.Count; i++)
            {
                StayEventRecord ev = res.StayEvents[i];
                if (ev.Code == StayEventCode.IncidentResolvedWell || ev.Code == StayEventCode.IncidentIgnored)
                {
                    sum += ev.Delta;
                }
            }

            return sum;
        }

        private static float Clamp0100(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }

        private static GuestReview BuildTemplatedReview(
            ReviewId reviewId,
            Reservation reservation,
            GameDate day,
            GuestSegment segment,
            float overallScore,
            SatisfactionBreakdown breakdown)
        {
            // Strictly ground review drivers in StayEventRecords (no hallucinated prose!).
            var posEvents = new List<StayEventRecord>();
            var negEvents = new List<StayEventRecord>();
            for (int i = 0; i < reservation.StayEvents.Count; i++)
            {
                StayEventRecord ev = reservation.StayEvents[i];
                if (ev.Delta > 0f) posEvents.Add(ev);
                else if (ev.Delta < 0f) negEvents.Add(ev);
            }

            posEvents.Sort((a, b) => Math.Abs(b.Delta).CompareTo(Math.Abs(a.Delta)));
            negEvents.Sort((a, b) => Math.Abs(b.Delta).CompareTo(Math.Abs(a.Delta)));

            var positiveDrivers = new List<string>(posEvents.Count);
            for (int i = 0; i < posEvents.Count; i++)
            {
                string label = FormatStayEventDriver(posEvents[i].Code);
                if (!positiveDrivers.Contains(label)) positiveDrivers.Add(label);
            }

            var negativeDrivers = new List<string>(negEvents.Count);
            for (int i = 0; i < negEvents.Count; i++)
            {
                string label = FormatStayEventDriver(negEvents[i].Code);
                if (!negativeDrivers.Contains(label)) negativeDrivers.Add(label);
            }

            string bestFactor = GetHighestFactor(breakdown);
            string worstFactor = GetLowestFactor(breakdown);
            string posLabel = positiveDrivers.Count > 0 ? positiveDrivers[0] : FormatFactor(bestFactor);
            string negLabel = negativeDrivers.Count > 0 ? negativeDrivers[0] : FormatFactor(worstFactor);

            string headline;
            string templateKey;
            string body;

            if (reservation.IsCritic)
            {
                headline = overallScore >= 80f ? "Critic Review: Outstanding" : overallScore >= 55f ? "Critic Review: Promising" : "Critic Review: Needs Work";
                templateKey = "review.critic." + (overallScore >= 80f ? "high" : overallScore >= 55f ? "mid" : "low");
                body = negativeDrivers.Count > 0
                    ? $"Inspector noted {posLabel}, but flagged {negLabel}."
                    : $"Inspector praised {posLabel} throughout the stay.";
            }
            else if (overallScore >= 80f)
            {
                headline = "Great stay!";
                templateKey = "review.positive." + bestFactor;
                body = negativeDrivers.Count > 0
                    ? $"Loved the {posLabel}. Minor note: {negLabel}."
                    : $"Loved the {posLabel} during my stay. Would gladly return.";
            }
            else if (overallScore >= 55f)
            {
                headline = "Solid, with room to improve";
                templateKey = "review.mixed." + bestFactor + "." + worstFactor;
                body = $"Appreciated the {posLabel}, though {negLabel} could be better.";
            }
            else
            {
                headline = "Disappointing experience";
                templateKey = "review.negative." + worstFactor;
                body = $"Issues with {negLabel} fell well below expectations during this visit.";
            }

            return new GuestReview(
                reviewId,
                reservation.Id,
                day,
                segment,
                overallScore,
                breakdown,
                headline,
                templateKey,
                body,
                positiveDrivers,
                negativeDrivers,
                reservation.IsCritic);
        }

        private static string FormatStayEventDriver(StayEventCode code)
        {
            switch (code)
            {
                case StayEventCode.FastCheckIn: return "Fast check-in";
                case StayEventCode.SlowCheckIn: return "Slow check-in wait";
                case StayEventCode.SpotlessRoom: return "Spotless room";
                case StayEventCode.DirtyRoom: return "Dirty or unready room";
                case StayEventCode.UpgradedFurniture: return "Upgraded furniture";
                case StayEventCode.RoomBroken: return "Room maintenance issue";
                case StayEventCode.IncidentResolvedWell: return "Great service recovery";
                case StayEventCode.IncidentIgnored: return "Unresolved incident";
                case StayEventCode.GreatPrice: return "Great value rate";
                case StayEventCode.Overpriced: return "Overpriced stay";
                default: return code.ToString();
            }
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

            decimal cash = world.Ledger.CurrentBalance.Amount;
            bool wasInOverdraft = world.Hotel.ConsecutiveOverdraftDays > 0;
            bool wasWarningActive = world.Hotel.IsInsolvencyWarning;
            world.Hotel.UpdateOverdraftDays(cash);
            bool isInOverdraft = world.Hotel.ConsecutiveOverdraftDays > 0;

            if (wasInOverdraft || isInOverdraft)
            {
                context.Emit(new OverdraftWarningChangedEvent(
                    context.CurrentGameMinute,
                    isInOverdraft,
                    world.Hotel.ConsecutiveOverdraftDays));
            }

            if (!isInOverdraft)
            {
                if (wasWarningActive)
                {
                    world.Hotel.ClearInsolvencyWarning();
                    context.Emit(new InsolvencyClearedEvent(context.CurrentGameMinute, world.Ledger.CurrentBalance));
                }

                return;
            }

            // Wave I Insolvency Ladder: Day 14 in overdraft triggers warning + 15-day countdown.
            int recoveryDays = cfg.Challenge.InsolvencyRecoveryDays;
            if (!world.Hotel.IsInsolvencyWarning)
            {
                if (world.Hotel.ConsecutiveOverdraftDays >= cfg.OverdraftGraceDays)
                {
                    if (recoveryDays <= 0)
                    {
                        if (!HasEligibleLoan(world, cfg))
                        {
                            world.Hotel.TriggerBankruptcy(BankruptcyReason.GracePeriodExpired);
                            context.Emit(new BankruptcyTriggeredEvent(
                                context.CurrentGameMinute,
                                BankruptcyReason.GracePeriodExpired,
                                world.Ledger.CurrentBalance));
                        }
                    }
                    else
                    {
                        world.Hotel.SetInsolvencyState(true, recoveryDays);
                        world.Hotel.ActivateCrisisRecovery(context.CurrentDay.DayIndex, cfg.Challenge.CrisisRecoveryDampingDays);
                        context.Emit(new InsolvencyWarningEvent(
                            context.CurrentGameMinute,
                            world.Hotel.ConsecutiveOverdraftDays,
                            recoveryDays,
                            world.Ledger.CurrentBalance));
                    }
                }
            }
            else
            {
                int remaining = world.Hotel.InsolvencyRecoveryDaysRemaining - 1;
                if (remaining <= 0)
                {
                    world.Hotel.SetInsolvencyState(true, 0);
                    world.Hotel.TriggerBankruptcy(BankruptcyReason.InsolvencyCountdownExpired);
                    context.Emit(new BankruptcyTriggeredEvent(
                        context.CurrentGameMinute,
                        BankruptcyReason.InsolvencyCountdownExpired,
                        world.Ledger.CurrentBalance));
                }
                else
                {
                    world.Hotel.SetInsolvencyState(true, remaining);
                }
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
