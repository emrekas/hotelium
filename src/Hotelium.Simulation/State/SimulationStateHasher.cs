using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Hotelium.Domain.Building;
using Hotelium.Domain.Economy;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Simulation.Clock;
using Hotelium.Simulation.Randomness;
using Hotelium.Simulation.Scheduling;

namespace Hotelium.Simulation.State
{
    /// <summary>
    /// Computes a canonical SHA-256 digest over simulation state, ledger, entities,
    /// scheduled events, and all 5 PCG32 RNG streams (06-simulation-architecture.md §8, NFR-002).
    /// </summary>
    public static class SimulationStateHasher
    {
        public static string ComputeHash(
            SimulationWorld world,
            SimulationClock clock,
            SimulationRandomStreams random,
            MinHeapPriorityQueue<ScheduledEvent> scheduler)
        {
            if (world is null) throw new ArgumentNullException(nameof(world));
            if (clock is null) throw new ArgumentNullException(nameof(clock));
            if (random is null) throw new ArgumentNullException(nameof(random));
            if (scheduler is null) throw new ArgumentNullException(nameof(scheduler));

            var sb = new StringBuilder(4096);

            // Clock & Hotel
            sb.Append("CLK|").Append(clock.TotalGameMinutes).Append('|')
              .Append((int)clock.Speed).Append('|')
              .Append(scheduler.NextSequenceId).Append('\n');

            var h = world.Hotel;
            sb.Append("HTL|").Append(h.Id).Append('|')
              .Append((int)h.CurrentTier).Append('|')
              .Append(h.ProfitableMonthsCount).Append('|')
              .Append(h.ConsecutiveOverdraftDays).Append('|')
              .Append(h.IsBankrupt ? '1' : '0').Append('|')
              .Append(h.BankruptcyCause.HasValue ? ((int)h.BankruptcyCause.Value).ToString(CultureInfo.InvariantCulture) : "N").Append('|')
              .Append(h.TurnedAwayTodayCount).Append('|')
              .Append(h.TotalTurnedAwayCount).Append('|')
              .Append(h.LastCandidateRefreshDay).Append('|')
              .Append(h.PeakBookableRooms).Append('|')
              .Append(FmtFloat(h.PeakReputation)).Append('|')
              .Append(FmtDecimal(h.PeakRevPar)).Append('|')
              .Append((int)h.Difficulty).Append('|')
              .Append(h.IsInsolvencyWarning ? '1' : '0').Append('|')
              .Append(h.InsolvencyRecoveryDaysRemaining).Append('|')
              .Append(h.CrisisRecoveryUntilDay).Append('|')
              .Append(FmtDecimal(h.TotalRenovationSpend)).Append('\n');

            // FloorGrid (rooms sorted by Id)
            var grid = world.FloorGrid;
            sb.Append("GRD|").Append(grid.Width).Append('|')
              .Append(grid.Height).Append('|')
              .Append(grid.ExpansionCount).Append('|')
              .Append(grid.UnlockedFloors).Append('|')
              .Append(grid.TopologyVersion).Append('|')
              .Append(grid.EntranceTile.X).Append(',').Append(grid.EntranceTile.Y).Append('\n');

            var rooms = new List<PlacedRoom>(grid.Rooms);
            rooms.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < rooms.Count; i++)
            {
                PlacedRoom r = rooms[i];
                sb.Append("RM|").Append(r.Id).Append('|')
                  .Append((int)r.Category).Append('|')
                  .Append(r.FloorIndex).Append('|')
                  .Append(r.LinkedUnitId.HasValue ? r.LinkedUnitId.Value.ToString() : "N").Append('|')
                  .Append(r.Bounds.X).Append(',').Append(r.Bounds.Y).Append(',')
                  .Append(r.Bounds.Width).Append(',').Append(r.Bounds.Height).Append('|')
                  .Append(r.IsConnectedToEntrance ? '1' : '0').Append('|')
                  .Append(r.IsConnectedToReception ? '1' : '0').Append('|')
                  .Append(FmtDecimal(r.BuildCostPaid.Amount));
                if (r.InstalledFurnitureKeys.Count > 0)
                {
                    sb.Append('|');
                    for (int f = 0; f < r.InstalledFurnitureKeys.Count; f++)
                    {
                        if (f > 0) sb.Append(';');
                        sb.Append(r.InstalledFurnitureKeys[f]);
                    }
                }
                sb.Append('\n');
            }

            // RoomTypes (sorted)
            for (int i = 0; i < world.SortedRoomTypes.Count; i++)
            {
                RoomType rt = world.SortedRoomTypes[i];
                sb.Append("RT|").Append(rt.Id).Append('|')
                  .Append(FmtDecimal(rt.PlayerNightlyRate.Amount)).Append('|')
                  .Append(rt.IsUnlocked ? '1' : '0').Append('\n');
            }

            // Units (sorted)
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                sb.Append("UN|").Append(u.Id).Append('|')
                  .Append(u.PlacedRoomId.HasValue ? u.PlacedRoomId.Value.ToString() : "N").Append('|')
                  .Append((int)u.Condition).Append('|')
                  .Append((int)u.Maintenance).Append('|')
                  .Append(FmtFloat(u.WearLevel)).Append('|')
                  .Append(u.IsOccupied ? '1' : '0').Append('|')
                  .Append(u.CurrentReservationId.HasValue ? u.CurrentReservationId.Value.ToString() : "N").Append('|')
                  .Append(u.IsConnected ? '1' : '0').Append('|')
                  .Append(u.RenovatedUntilDay).Append('|')
                  .Append(u.LastRenovatedOnDay).Append('\n');
            }

            // Guests (sorted)
            var guests = new List<Guest>(world.Guests);
            guests.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < guests.Count; i++)
            {
                Guest g = guests[i];
                sb.Append("GS|").Append(g.Id).Append('|')
                  .Append((int)g.Segment).Append('|')
                  .Append(g.PartySize).Append('|')
                  .Append(g.DesiredStayNights).Append('|')
                  .Append(FmtDecimal(g.FairPriceBudget.Amount));
                if (g.Traits.Count > 0)
                {
                    sb.Append('|');
                    for (int t = 0; t < g.Traits.Count; t++)
                    {
                        if (t > 0) sb.Append(',');
                        sb.Append((int)g.Traits[t]);
                    }
                }
                sb.Append('\n');
            }

            // Reservations (sorted)
            var reservations = new List<Reservation>(world.Reservations);
            reservations.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation r = reservations[i];
                sb.Append("RS|").Append(r.Id).Append('|')
                  .Append(r.GuestId).Append('|')
                  .Append(r.AssignedUnitId.HasValue ? r.AssignedUnitId.Value.ToString() : "N").Append('|')
                  .Append(r.CheckInDate.DayIndex).Append('|')
                  .Append(r.CheckOutDate.DayIndex).Append('|')
                  .Append(FmtDecimal(r.LockedNightlyRate.Amount)).Append('|')
                  .Append((int)r.Status).Append('|')
                  .Append(FmtDecimal(r.Folio.TotalPosted.Amount)).Append('|')
                  .Append(FmtDecimal(r.Folio.TotalPaid.Amount)).Append('|')
                  .Append((int)r.Folio.Status).Append('|')
                  .Append((int)r.Channel).Append('|')
                  .Append(r.IsCritic ? '1' : '0').Append('|')
                  .Append(r.CriticRevealed ? '1' : '0');
                if (r.StayEvents.Count > 0)
                {
                    sb.Append('|');
                    for (int se = 0; se < r.StayEvents.Count; se++)
                    {
                        if (se > 0) sb.Append(';');
                        StayEventRecord rec = r.StayEvents[se];
                        sb.Append(rec.GameMinute).Append(':').Append((int)rec.Code).Append(':').Append(FmtFloat(rec.Delta));
                    }
                }
                sb.Append('\n');
            }

            // Stays (sorted)
            var stays = new List<Stay>(world.Stays);
            stays.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < stays.Count; i++)
            {
                Stay s = stays[i];
                sb.Append("ST|").Append(s.Id).Append('|')
                  .Append(s.ReservationId).Append('|')
                  .Append(s.ActualCheckInMinute).Append('|')
                  .Append(s.ActualCheckOutMinute.HasValue ? s.ActualCheckOutMinute.Value.ToString(CultureInfo.InvariantCulture) : "N").Append('|')
                  .Append(s.CheckInWaitMinutes).Append('|')
                  .Append(s.ExperiencedUnreadyRoomDelay ? '1' : '0').Append('|')
                  .Append((int)s.ConditionAtCheckIn).Append('|')
                  .Append(s.FinalSatisfactionScore.HasValue ? FmtFloat(s.FinalSatisfactionScore.Value) : "N").Append('\n');
            }

            // Employees (sorted)
            for (int i = 0; i < world.SortedEmployees.Count; i++)
            {
                Employee e = world.SortedEmployees[i];
                sb.Append("EM|").Append(e.Id).Append('|')
                  .Append((int)e.Role).Append('|')
                  .Append(e.Skill).Append('|')
                  .Append(FmtFloat(e.Morale)).Append('|')
                  .Append(FmtFloat(e.Fatigue)).Append('|')
                  .Append(e.ConsecutiveLowMoraleDays).Append('|')
                  .Append(e.LowMoraleWarningIssued ? '1' : '0').Append('|')
                  .Append((int)e.State).Append('|')
                  .Append(e.CurrentTile.X).Append(',').Append(e.CurrentTile.Y).Append('|')
                  .Append(FmtFloat(e.MoveProgress)).Append('|')
                  .Append(e.CurrentTaskId.HasValue ? e.CurrentTaskId.Value.ToString() : "N").Append('|')
                  .Append(e.BreakMinutesRemaining).Append('|')
                  .Append(FmtDecimal(e.MonthlySalary.Amount)).Append('|')
                  .Append(e.ShiftStartMinuteOfDay).Append('|')
                  .Append(e.ShiftDurationMinutes).Append('|')
                  .Append(FmtFloat(e.ActiveTaskSpeedMultiplier)).Append('|')
                  .Append(FmtFloat(e.ActiveTaskFatigueMultiplier)).Append('|')
                  .Append(e.PoachRiskActive ? '1' : '0').Append('|')
                  .Append(e.PoachExpiresOnDay).Append('|')
                  .Append(e.PoachRivalId).Append('|')
                  .Append(FmtDecimal(e.PoachOfferSalary)).Append('|')
                  .Append(e.RetentionProtectedUntilDay).Append('\n');
            }

            // Candidate pool (sorted)
            var candidates = new List<EmployeeCandidate>(world.CandidatePool);
            candidates.Sort((a, b) => a.CandidateId.CompareTo(b.CandidateId));
            for (int i = 0; i < candidates.Count; i++)
            {
                EmployeeCandidate c = candidates[i];
                sb.Append("CD|").Append(c.CandidateId).Append('|')
                  .Append((int)c.Role).Append('|')
                  .Append(c.Skill).Append('|')
                  .Append(FmtDecimal(c.MonthlySalary.Amount)).Append('\n');
            }

            // Tasks (sorted)
            var tasks = new List<OperationalTask>(world.Tasks);
            tasks.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < tasks.Count; i++)
            {
                OperationalTask t = tasks[i];
                sb.Append("TK|").Append(t.Id).Append('|')
                  .Append((int)t.Type).Append('|')
                  .Append((int)t.Status).Append('|')
                  .Append(t.AssignedEmployeeId.HasValue ? t.AssignedEmployeeId.Value.ToString() : "N").Append('|')
                  .Append(FmtFloat(t.RemainingWorkMinutes)).Append('|')
                  .Append(t.CompletedAtGameMinute.HasValue ? t.CompletedAtGameMinute.Value.ToString(CultureInfo.InvariantCulture) : "N").Append('\n');
            }

            // Ledger (strict append order)
            sb.Append("LDG|").Append(world.Ledger.CurrencyCode).Append('|')
              .Append(FmtDecimal(world.Ledger.CurrentBalance.Amount)).Append('|')
              .Append(world.Ledger.Transactions.Count).Append('\n');

            var txs = world.Ledger.Transactions;
            for (int i = 0; i < txs.Count; i++)
            {
                FinancialTransaction tx = txs[i];
                sb.Append("TX|").Append(tx.Id).Append('|')
                  .Append(tx.GameMinute).Append('|')
                  .Append(tx.BusinessDay.DayIndex).Append('|')
                  .Append((int)tx.Category).Append('|')
                  .Append(FmtDecimal(tx.SignedAmount.Amount)).Append('\n');
            }

            var snaps = world.Ledger.DailySnapshots;
            for (int i = 0; i < snaps.Count; i++)
            {
                DailyFinancialSnapshot sn = snaps[i];
                sb.Append("SN|").Append(sn.Day.DayIndex).Append('|')
                  .Append(sn.AvailableRooms).Append('|')
                  .Append(sn.SoldRooms).Append('|')
                  .Append(FmtDecimal(sn.RoomRevenue.Amount)).Append('|')
                  .Append(FmtDecimal(sn.OperatingExpenses.Amount)).Append('|')
                  .Append(FmtDecimal(sn.OperatingProfit.Amount)).Append('|')
                  .Append(FmtDecimal(sn.NetCashFlow.Amount)).Append('|')
                  .Append(FmtFloat(sn.OccupancyPercent)).Append('|')
                  .Append(FmtDecimal(sn.Adr.Amount)).Append('|')
                  .Append(FmtDecimal(sn.RevPar.Amount)).Append('|')
                  .Append(FmtDecimal(sn.EndingCash.Amount)).Append('|')
                  .Append(FmtDecimal(sn.AncillaryRevenue.Amount)).Append('|')
                  .Append(FmtDecimal(sn.Goppar.Amount)).Append('\n');
            }

            // Loans (sorted)
            for (int i = 0; i < world.SortedLoans.Count; i++)
            {
                Loan l = world.SortedLoans[i];
                sb.Append("LN|").Append(l.Id).Append('|')
                  .Append((int)l.Tier).Append('|')
                  .Append(FmtDecimal(l.RemainingPrincipal.Amount)).Append('|')
                  .Append(l.RemainingMonths).Append('\n');
            }

            // Marketing & Reputation
            sb.Append("MKT|").Append((int)world.Marketing.ActiveTier).Append('\n');
            sb.Append("REP|").Append(FmtFloat(world.Reputation.Score)).Append('|')
              .Append(world.Reputation.Reviews.Count).Append('\n');

            var reviews = new List<GuestReview>(world.Reputation.Reviews);
            reviews.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < reviews.Count; i++)
            {
                GuestReview rv = reviews[i];
                sb.Append("RV|").Append(rv.Id).Append('|')
                  .Append(rv.ReservationId).Append('|')
                  .Append(FmtFloat(rv.OverallScore)).Append('|')
                  .Append(rv.BodyTemplateKey).Append('|')
                  .Append(rv.IsCriticReview ? '1' : '0').Append('|')
                  .Append(rv.PositiveDrivers.Count).Append(':').Append(rv.NegativeDrivers.Count).Append('\n');
            }

            // Wave G+H global policy, channel mix, prestige, daily accumulators
            sb.Append("POL|").Append(FmtFloat(world.StaffPolicy.BreakFatigueThreshold)).Append('|')
              .Append((int)world.StaffPolicy.PressureLevel).Append('|')
              .Append(world.StaffPolicy.AutoBreakEnabled ? '1' : '0').Append('|')
              .Append(FmtFloat(world.OtaSharePercent)).Append('|')
              .Append(world.PrestigePoints).Append('|')
              .Append(world.NextCriticSpawnDay).Append('|')
              .Append(world.NextIncidentSpawnMinute).Append('|')
              .Append(world.CheckInsToday).Append('|')
              .Append(world.CheckOutsToday).Append('|')
              .Append(world.CriticVisitsToday).Append('|')
              .Append(world.IncidentsResolvedToday).Append('|')
              .Append(world.IncidentsEscalatedToday).Append('|')
              .Append(FmtFloat(world.SatisfactionSumToday)).Append('|')
              .Append(world.SatisfactionCountToday).Append('\n');

            AppendSortedCounts(sb, "PDC", world.PositiveDriverCountsToday);
            AppendSortedCounts(sb, "NDC", world.NegativeDriverCountsToday);

            // Incidents (sorted by Id)
            var incidents = new List<HotelIncident>(world.Incidents);
            incidents.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < incidents.Count; i++)
            {
                HotelIncident inc = incidents[i];
                sb.Append("INC|").Append(inc.Id).Append('|')
                  .Append((int)inc.Type).Append('|')
                  .Append((int)inc.Status).Append('|')
                  .Append(inc.EscalationDeadlineGameMinute).Append('|')
                  .Append(inc.Severity).Append('|')
                  .Append(FmtDecimal(inc.SuggestedCompensation)).Append('|')
                  .Append(inc.ChosenResponse.HasValue ? ((int)inc.ChosenResponse.Value).ToString(CultureInfo.InvariantCulture) : "N").Append('\n');
            }

            // NightReports (chronological)
            for (int i = 0; i < world.NightReports.Count; i++)
            {
                NightReportRecord nr = world.NightReports[i];
                sb.Append("NR|").Append(nr.DayNumber).Append('|')
                  .Append(FmtFloat(nr.OccupancyPercent)).Append('|')
                  .Append(FmtDecimal(nr.Goppar)).Append('|')
                  .Append(nr.CheckIns).Append('|')
                  .Append(nr.CheckOuts).Append('|')
                  .Append(nr.CriticVisits).Append('|')
                  .Append(nr.IncidentsResolved).Append('|')
                  .Append(nr.IncidentsEscalated).Append('\n');
            }

            // RoomTemplates (sorted by Id)
            var templates = new List<RoomBlueprint>(world.RoomTemplates);
            templates.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < templates.Count; i++)
            {
                RoomBlueprint bp = templates[i];
                sb.Append("BP|").Append(bp.Id).Append('|')
                  .Append(bp.Name).Append('|')
                  .Append((int)bp.Category).Append('|')
                  .Append(bp.Width).Append('x').Append(bp.Height).Append('|')
                  .Append(bp.InstalledFurnitureKeys.Count).Append('\n');
            }

            // Wave I Rivals (sorted by Id)
            var rivals = new List<RivalHotelState>(world.Rivals);
            rivals.Sort((a, b) => string.Compare(a.Id, b.Id, StringComparison.Ordinal));
            for (int i = 0; i < rivals.Count; i++)
            {
                RivalHotelState r = rivals[i];
                sb.Append("RVL|").Append(r.Id).Append('|')
                  .Append((int)r.Archetype).Append('|')
                  .Append(FmtFloat(r.Stars)).Append('|')
                  .Append(FmtDecimal(r.BaseRate)).Append('|')
                  .Append(FmtDecimal(r.CurrentRate)).Append('|')
                  .Append(FmtDecimal(r.OperatingCostFloor)).Append('|')
                  .Append(FmtFloat(r.Occupancy)).Append('|')
                  .Append(FmtFloat(r.MarketShare)).Append('|')
                  .Append(FmtFloat(r.MarketingBudget)).Append('|')
                  .Append((int)r.ActiveAction).Append('|')
                  .Append(r.ActiveActionUntilDay).Append('|')
                  .Append(FmtFloat(r.ActiveActionMagnitude)).Append('|')
                  .Append(r.PlayerCounterPromoUntilDay).Append('|')
                  .Append(r.LastMatchedOnDay.HasValue ? r.LastMatchedOnDay.Value.ToString(CultureInfo.InvariantCulture) : "N").Append('|')
                  .Append(r.CooldownUntilDay).Append('|')
                  .Append(r.RecentActions.Count).Append('\n');
            }

            // Wave I Macro Economy & Compliance
            sb.Append("MAC|").Append((int)world.MacroEconomy.Phase).Append('|')
              .Append(FmtFloat(world.MacroEconomy.LaggedDemandIndex)).Append('|')
              .Append(world.MacroEconomy.WeeksInPhase).Append('|')
              .Append(world.MacroEconomy.LastUpdatedWeekIndex).Append('\n');

            sb.Append("CMP|").Append(world.Compliance.NextInspectionDayIndex).Append('|')
              .Append((int)world.Compliance.NextInspectionType).Append('|')
              .Append(world.Compliance.LastInspectionScore.HasValue ? world.Compliance.LastInspectionScore.Value.ToString(CultureInfo.InvariantCulture) : "N").Append('|')
              .Append(world.Compliance.LastInspectionDayIndex.HasValue ? world.Compliance.LastInspectionDayIndex.Value.ToString(CultureInfo.InvariantCulture) : "N").Append('\n');

            var violations = new List<ComplianceViolation>(world.Compliance.Violations);
            violations.Sort((a, b) => a.Id.CompareTo(b.Id));
            for (int i = 0; i < violations.Count; i++)
            {
                ComplianceViolation v = violations[i];
                sb.Append("VL|").Append(v.Id).Append('|')
                  .Append((int)v.Type).Append('|')
                  .Append(v.Severity).Append('|')
                  .Append(FmtDecimal(v.DailyFineRate)).Append('|')
                  .Append(v.IssuedOnDay).Append('|')
                  .Append(v.DaysOpen).Append('|')
                  .Append(v.IsResolved ? '1' : '0').Append('|')
                  .Append(v.ResolvedOnDay.HasValue ? v.ResolvedOnDay.Value.ToString(CultureInfo.InvariantCulture) : "N").Append('\n');
            }

            // GuestAgents (sorted by ReservationId)
            var guestAgents = new List<GuestAgent>(world.GuestAgents);
            guestAgents.Sort((a, b) => a.ReservationId.CompareTo(b.ReservationId));
            for (int i = 0; i < guestAgents.Count; i++)
            {
                GuestAgent ga = guestAgents[i];
                sb.Append("GA|").Append(ga.ReservationId).Append('|')
                  .Append((int)ga.VisualState).Append('|')
                  .Append(ga.CurrentTile.X).Append(',').Append(ga.CurrentTile.Y).Append('|')
                  .Append(ga.TargetTile.X).Append(',').Append(ga.TargetTile.Y).Append('|')
                  .Append(FmtFloat(ga.MoveProgress)).Append('|')
                  .Append(FmtFloat(ga.MoodScore)).Append('|')
                  .Append(ga.StateTimerMinutes).Append('|')
                  .Append(ga.WanderCooldownMinutes).Append('\n');
            }

            // Mentor Missions
            var mm = world.MentorMissions;
            sb.Append("MM|").Append(mm.TotalCheckIns).Append('|')
              .Append(mm.TotalCheckOuts).Append('|')
              .Append(mm.TotalIncidentsResolved).Append('|');
            if (mm.CompletedMissionIds.Count > 0)
            {
                var comp = new List<string>(mm.CompletedMissionIds);
                comp.Sort(StringComparer.Ordinal);
                for (int i = 0; i < comp.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(comp[i]);
                }
            }
            sb.Append('|');
            if (mm.ClaimedMissionIds.Count > 0)
            {
                var clm = new List<string>(mm.ClaimedMissionIds);
                clm.Sort(StringComparer.Ordinal);
                for (int i = 0; i < clm.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(clm[i]);
                }
            }
            sb.Append('\n');

            // Research
            var res = world.Research;
            sb.Append("RES|").Append(res.ActiveNodeId ?? "").Append('|')
              .Append(res.ActiveDaysProgress).Append('|')
              .Append(res.ActiveDaysRequired).Append('|');
            if (res.CompletedNodeIds.Count > 0)
            {
                var completed = new List<string>(res.CompletedNodeIds);
                completed.Sort(StringComparer.Ordinal);
                for (int i = 0; i < completed.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(completed[i]);
                }
            }
            sb.Append('\n');

            // Empire
            var empState = world.Empire;
            sb.Append("EMP|").Append(empState.ActiveBranchId).Append('|')
              .Append(empState.ActiveCountryCode).Append('|')
              .Append((int)empState.ActiveConcept).Append('|')
              .Append(empState.TotalEmpireDailyProfitLastDay.ToString("0.00", CultureInfo.InvariantCulture)).Append('|')
              .Append(empState.Branches.Count).Append('\n');
            for (int i = 0; i < empState.Branches.Count; i++)
            {
                var b = empState.Branches[i];
                sb.Append("BR|").Append(b.BranchId).Append('|')
                  .Append(b.CountryCode).Append('|')
                  .Append((int)b.Concept).Append('|')
                  .Append(b.Level).Append('|')
                  .Append(b.RoomCount).Append('|')
                  .Append(b.UnlockedFloors).Append('\n');
            }

            // Executive Decisions
            var dec = world.Decisions;
            sb.Append("DEC|").Append(dec.NextDecisionDay).Append('|')
              .Append(dec.DemandBoostUntilDay).Append('|')
              .Append(dec.ActiveDemandBoostMultiplier.ToString("0.000", CultureInfo.InvariantCulture)).Append('|')
              .Append(dec.TotalResolvedCount).Append('|')
              .Append(dec.ActiveDecisions.Count).Append('\n');
            for (int i = 0; i < dec.ActiveDecisions.Count; i++)
            {
                var d = dec.ActiveDecisions[i];
                sb.Append("DI|").Append(d.Id).Append('|')
                  .Append(d.IsResolved ? '1' : '0').Append('|')
                  .Append(d.ExpiresOnDay).Append('\n');
            }

            // Scheduled events (strict dequeue order)
            var events = scheduler.ToOrderedList();
            for (int i = 0; i < events.Count; i++)
            {
                ScheduledEvent ev = events[i];
                sb.Append("EV|").Append(ev.ExecuteAtGameMinute).Append('|')
                  .Append(ev.SequenceId).Append('|')
                  .Append(ev.EventType).Append('|')
                  .Append(ev.ReferenceId.HasValue ? ev.ReferenceId.Value.ToString() : "N").Append('|')
                  .Append(ev.IntPayload.HasValue ? ev.IntPayload.Value.ToString(CultureInfo.InvariantCulture) : "N").Append('|')
                  .Append(ev.StringPayload ?? string.Empty).Append('\n');
            }

            // 5 PCG32 RNG streams
            var rngStates = random.CaptureAll();
            for (int i = 0; i < SimulationRngNames.AllOrdered.Length; i++)
            {
                string key = SimulationRngNames.AllOrdered[i];
                RngStreamState st = rngStates[key];
                sb.Append("RNG|").Append(key).Append('|')
                  .Append(st.StateDecimalString).Append('|')
                  .Append(st.IncrementDecimalString).Append('\n');
            }

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(bytes);
                var hex = new StringBuilder(hash.Length * 2);
                for (int i = 0; i < hash.Length; i++)
                {
                    hex.Append(hash[i].ToString("x2", CultureInfo.InvariantCulture));
                }

                return hex.ToString();
            }
        }

        private static string FmtFloat(float value)
        {
            if (value == 0f) value = 0f; // normalize -0.0f
            return value.ToString("R", CultureInfo.InvariantCulture);
        }

        private static string FmtDecimal(decimal value)
            => value.ToString("0.00####", CultureInfo.InvariantCulture);

        private static void AppendSortedCounts(StringBuilder sb, string tag, Dictionary<string, int> counts)
        {
            if (counts.Count == 0) return;
            var keys = new List<string>(counts.Keys);
            keys.Sort(StringComparer.Ordinal);
            sb.Append(tag).Append('|');
            for (int i = 0; i < keys.Count; i++)
            {
                if (i > 0) sb.Append(';');
                sb.Append(keys[i]).Append('=').Append(counts[keys[i]]);
            }
            sb.Append('\n');
        }
    }
}
