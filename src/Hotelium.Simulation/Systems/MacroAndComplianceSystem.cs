using System;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Rooms;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// Runs weekly macroeconomic cycle transitions and periodic municipal Hygiene / FireSafety
    /// inspections with daily accruing violation fines and paid/auto remediation.
    /// </summary>
    public sealed class MacroAndComplianceSystem : ISimulationSystem
    {
        public string Name => "MacroAndCompliance";

        public void Tick(SimulationContext context)
        {
            if (!context.NightAuditTriggeredThisTick)
            {
                return;
            }

            var world = context.World;
            var cfg = context.Config;
            ChallengeConfig cc = cfg.Challenge;
            int dayIndex = context.NightAuditDay.DayIndex;

            // 1. Weekly macroeconomic state machine.
            if (dayIndex > 0 && (dayIndex % 7 == 0))
            {
                int weekIndex = dayIndex / 7;
                EconomicPhase previous = world.MacroEconomy.Phase;
                double transitionRoll = context.Random.Event.NextDouble();
                double directionRoll = context.Random.Event.NextDouble();
                bool changed = world.MacroEconomy.TickWeekly(
                    weekIndex,
                    transitionRoll,
                    directionRoll,
                    cc.MacroMinWeeksInPhase,
                    cc.MacroWeeklyTransitionChance,
                    cc.MacroDemandLagRate);

                if (changed)
                {
                    context.Emit(new EconomicPhaseChangedEvent(
                        context.CurrentGameMinute,
                        previous,
                        world.MacroEconomy.Phase,
                        world.MacroEconomy.LaggedDemandIndex));
                }
            }

            // 2. Auto-clear violations if property now meets standards; charge daily fines for remaining ones.
            ComplianceState compliance = world.Compliance;
            for (int i = 0; i < compliance.Violations.Count; i++)
            {
                ComplianceViolation v = compliance.Violations[i];
                if (v.IsResolved) continue;

                if (MeetsStandardForAutoClear(world, v.Type))
                {
                    v.Resolve(dayIndex);
                    context.Emit(new InspectionViolationResolvedEvent(
                        context.CurrentGameMinute, v.Id, v.Type, remediationCost: 0m, autoCleared: true));
                    continue;
                }

                v.IncrementDayOpen();
            }

            // Note: Daily inspection fines are debited inside EconomyAndAuditSystem on NightAudit
            // so the Night Audit daily snapshot and transaction totals match cleanly.

            // 3. Risk-based municipal inspection check.
            if (dayIndex >= compliance.NextInspectionDayIndex)
            {
                RunInspection(context, compliance.NextInspectionType, dayIndex);
            }
        }

        public static InspectionRecord RunInspection(SimulationContext context, InspectionType type, int dayIndex)
        {
            var world = context.World;
            var cfg = context.Config;
            ChallengeConfig cc = cfg.Challenge;
            ComplianceState compliance = world.Compliance;

            int score = ComputeInspectionScore(context, type);
            bool passed = score >= cc.InspectionPassScore;
            Guid? violationId = null;
            string summary;

            if (passed)
            {
                world.Reputation.ApplyDirectDelta(cc.InspectionPassReputationBonus);
                compliance.NextInspectionDayIndex = dayIndex + Math.Max(7, cc.InspectionPassCadenceDays);
                summary = $"{type} inspection PASSED ({score}/100). +{cc.InspectionPassReputationBonus:0.0} reputation.";
            }
            else
            {
                int shortfall = cc.InspectionPassScore - score;
                int severity = Math.Max(1, Math.Min(5, 1 + (shortfall / 12)));
                decimal dailyFineRate = decimal.Round(
                    cc.InspectionBaseDailyFine * cfg.GetDifficultyPreset(world.Hotel.Difficulty).CostOfGoodsMultiplier,
                    2,
                    MidpointRounding.AwayFromZero);
                var violation = new ComplianceViolation(
                    context.Random.Event.NextDeterministicGuid(),
                    type,
                    severity,
                    dailyFineRate,
                    dayIndex,
                    $"{type} score {score}/100 (required {cc.InspectionPassScore}).");
                compliance.AddViolation(violation);
                violationId = violation.Id;

                world.Reputation.ApplyDirectDelta(-cc.InspectionFailReputationPenalty);
                world.Hotel.ActivateCrisisRecovery(dayIndex, cc.CrisisRecoveryDampingDays);
                compliance.NextInspectionDayIndex = dayIndex + Math.Max(7, cc.InspectionFailCadenceDays);
                summary = $"{type} inspection FAILED ({score}/100). Severity {severity} violation issued ({violation.CurrentDailyFine:0.##}/day fine).";
            }

            compliance.LastInspectionScore = score;
            compliance.LastInspectionDayIndex = dayIndex;
            compliance.NextInspectionType = type == InspectionType.Hygiene ? InspectionType.FireSafety : InspectionType.Hygiene;

            var record = new InspectionRecord(
                context.Random.Event.NextDeterministicGuid(),
                dayIndex,
                type,
                score,
                passed,
                summary);
            compliance.AddHistory(record);

            context.Emit(new InspectionCompletedEvent(
                context.CurrentGameMinute,
                type,
                score,
                passed,
                violationId,
                summary));

            return record;
        }

        public static int ComputeInspectionScore(SimulationContext context, InspectionType type)
        {
            var world = context.World;
            context.Navigation.EnsureCacheValid(world.FloorGrid);

            int placedUnits = 0;
            int dirtyUnits = 0;
            int oooUnits = 0;
            float conditionSum = 0f;
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (!u.PlacedRoomId.HasValue || !u.IsConnected) continue;
                placedUnits++;
                if (u.Condition == UnitCondition.Dirty) dirtyUnits++;
                if (u.Maintenance == MaintenanceState.OutOfOrder) oooUnits++;
                conditionSum += u.ConditionScore;
            }

            float avgCondition = placedUnits > 0 ? conditionSum / placedUnits : 92f;
            float dirtyRatio = placedUnits > 0 ? (float)dirtyUnits / placedUnits : 0f;
            int activeIncidents = world.CountActiveIncidents();
            int recentEscalatedIncidents = 0;
            long sevenDaysAgo = context.CurrentGameMinute - (7L * GameDate.MinutesPerDay);
            for (int i = 0; i < world.Incidents.Count; i++)
            {
                HotelIncident inc = world.Incidents[i];
                if (inc.Status == IncidentStatus.Escalated && inc.EscalationDeadlineGameMinute >= sevenDaysAgo)
                {
                    recentEscalatedIncidents++;
                }
            }

            bool hasHk = false;
            bool hasTech = false;
            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee e = world.SortedEmployees[i];
                if (e.State == EmployeeState.Resigned) continue;
                if (e.Role == EmployeeRole.Housekeeper) hasHk = true;
                if (e.Role == EmployeeRole.MaintenanceTechnician) hasTech = true;
            }

            float score = 98f;
            float avgWear = 100f - avgCondition;
            if (type == InspectionType.Hygiene)
            {
                // Allow normal overnight turnover (up to 40% dirty rooms) and normal wear before maintenance trigger (60).
                float excessDirty = Math.Max(0f, dirtyRatio - 0.40f);
                score -= excessDirty * 65f;
                score -= Math.Max(0f, avgWear - 45f) * 0.55f;
                score -= oooUnits * 6f;
                if (!context.Navigation.HasConnectedHousekeepingRoom) score -= 12f;
                if (!hasHk && placedUnits > 0) score -= 10f;
            }
            else
            {
                score -= oooUnits * 14f;
                score -= Math.Max(0f, avgWear - 45f) * 0.55f;
                if (!context.Navigation.HasConnectedStaffRoom) score -= 6f;
                if (!hasTech && placedUnits > 0) score -= 10f;
            }

            score -= activeIncidents * 5f;
            score -= Math.Min(10f, recentEscalatedIncidents * 2f);

            int rounded = (int)Math.Round(score);
            if (rounded < 0) return 0;
            if (rounded > 100) return 100;
            return rounded;
        }

        public static DomainResult ResolveViolation(SimulationContext context, Guid violationId)
        {
            var world = context.World;
            var cfg = context.Config;
            ComplianceViolation? v = world.Compliance.GetViolation(violationId);
            if (v == null)
            {
                return DomainResult.Fail("VIOLATION_NOT_FOUND", $"Compliance violation '{violationId}' not found.");
            }

            if (v.IsResolved)
            {
                return DomainResult.Fail("VIOLATION_ALREADY_RESOLVED", "Compliance violation is already resolved.");
            }

            int rooms = Math.Max(1, context.Navigation.BuiltGuestRoomCount);
            DifficultyPresetConfig preset = cfg.GetDifficultyPreset(world.Hotel.Difficulty);
            decimal costAmount = decimal.Round(
                (cfg.Challenge.InspectionRemediationBaseCost + (rooms * cfg.Challenge.InspectionRemediationPerRoomCost)) * preset.CostOfGoodsMultiplier,
                2,
                MidpointRounding.AwayFromZero);
            Money cost = Money.Of(costAmount, world.Hotel.CurrencyCode);
            if (world.Ledger.CurrentBalance < cost)
            {
                return DomainResult.Fail("INSUFFICIENT_FUNDS", $"Need {cost} to remediate {v.Type} violation, have {world.Ledger.CurrentBalance}.");
            }

            EconomyAndAuditSystem.PostTransaction(
                context,
                TransactionCategory.MaintenanceRepair,
                -cost,
                $"{v.Type} compliance remediation",
                v.Id);

            // Bring deficient rooms up to passing threshold so violation doesn't immediately re-fail.
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (!u.PlacedRoomId.HasValue) continue;
                if (v.Type == InspectionType.Hygiene && u.Condition == UnitCondition.Dirty)
                {
                    u.SetCondition(UnitCondition.Clean);
                }
                if (u.Maintenance == MaintenanceState.OutOfOrder)
                {
                    u.SetMaintenance(MaintenanceState.None);
                }
                if (u.WearLevel > 25f)
                {
                    u.ResetWear(25f);
                }
            }

            v.Resolve(context.CurrentDay.DayIndex);
            context.Emit(new InspectionViolationResolvedEvent(context.CurrentGameMinute, v.Id, v.Type, costAmount, autoCleared: false));
            return DomainResult.Ok();
        }

        private static bool MeetsStandardForAutoClear(State.SimulationWorld world, InspectionType type)
        {
            int placed = 0;
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (!u.PlacedRoomId.HasValue || !u.IsConnected) continue;
                placed++;
                if (type == InspectionType.Hygiene && (u.Condition == UnitCondition.Dirty || u.WearLevel >= 40f))
                {
                    return false;
                }
                if (type == InspectionType.FireSafety && (u.Maintenance == MaintenanceState.OutOfOrder || u.WearLevel >= 60f))
                {
                    return false;
                }
            }

            return placed > 0;
        }
    }
}
