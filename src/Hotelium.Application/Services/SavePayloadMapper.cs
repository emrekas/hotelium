using System;
using System.Collections.Generic;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Building;
using Hotelium.Domain.Common;
using Hotelium.Domain.Economy;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Operations;
using Hotelium.Domain.Properties;
using Hotelium.Domain.Research;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Domain.World;
using Hotelium.Simulation.State;

namespace Hotelium.Application.Services
{
    /// <summary>
    /// Lossless 1:1 mapper between SimulationWorldSnapshot and persistence GameSavePayload.
    /// Keeps Hotelium.Simulation decoupled from Hotelium.Application.
    /// </summary>
    public static class SavePayloadMapper
    {
        public static GameSavePayload ToSavePayload(SimulationWorldSnapshot snapshot)
        {
            if (snapshot is null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            Hotel h = snapshot.Hotel;
            string currency = h.CurrencyCode;

            var payload = new GameSavePayload
            {
                Hotel = new HotelSaveData
                {
                    Id = h.Id.Value,
                    ExternalRef = ToExternalRefDto(h.ExternalRef),
                    Name = h.Name,
                    Description = h.Description,
                    Location = AddressSnapshot.FromDomain(h.Location),
                    TimeZone = h.TimeZone,
                    CurrencyCode = currency,
                    CheckInMinuteOfDay = h.CheckInTime.MinuteOfDay,
                    CheckOutMinuteOfDay = h.CheckOutTime.MinuteOfDay,
                    IsTestProperty = h.IsTestProperty,
                    ImportedAtUtc = h.ImportedAtUtc,
                    CurrentTier = h.CurrentTier,
                    ProfitableMonthsCount = h.ProfitableMonthsCount,
                    ConsecutiveOverdraftDays = h.ConsecutiveOverdraftDays,
                    IsBankrupt = h.IsBankrupt,
                    BankruptcyCause = h.BankruptcyCause,
                    TurnedAwayTodayCount = h.TurnedAwayTodayCount,
                    TotalTurnedAwayCount = h.TotalTurnedAwayCount,
                    LastCandidateRefreshDay = h.LastCandidateRefreshDay,
                    StartMode = h.StartMode,
                    PeakBookableRooms = h.PeakBookableRooms,
                    PeakReputation = h.PeakReputation,
                    PeakRevPar = h.PeakRevPar,
                    Difficulty = h.Difficulty,
                    IsInsolvencyWarning = h.IsInsolvencyWarning,
                    InsolvencyRecoveryDaysRemaining = h.InsolvencyRecoveryDaysRemaining,
                    CrisisRecoveryUntilDay = h.CrisisRecoveryUntilDay,
                    TotalRenovationSpend = h.TotalRenovationSpend
                },
                FloorGrid = MapFloorGrid(snapshot.FloorGrid),
                RoomTypes = MapRoomTypes(snapshot.RoomTypes),
                Units = MapUnits(snapshot.Units),
                Guests = MapGuests(snapshot.Guests),
                Reservations = MapReservations(snapshot.Reservations),
                Stays = MapStays(snapshot.Stays),
                Employees = MapEmployees(snapshot.Employees),
                CandidatePool = MapCandidates(snapshot.CandidatePool),
                Tasks = MapTasks(snapshot.Tasks),
                Ledger = MapLedger(snapshot.Ledger),
                Loans = MapLoans(snapshot.Loans),
                Marketing = new MarketingSaveData { ActiveTier = snapshot.Marketing.ActiveTier },
                Reputation = MapReputation(snapshot.Reputation),
                MarketEvents = MapMarketEvents(snapshot.MarketEvents),
                Simulation = MapSimulation(snapshot.Simulation),
                GuestAgents = MapGuestAgents(snapshot.GuestAgents),
                Incidents = MapIncidents(snapshot.Incidents),
                NightReports = MapNightReports(snapshot.NightReports),
                RoomTemplates = MapRoomTemplates(snapshot.RoomTemplates),
                Rivals = MapRivals(snapshot.Rivals),
                MacroEconomy = MapMacroEconomy(snapshot.MacroEconomy),
                Compliance = MapCompliance(snapshot.Compliance),
                MentorMissions = MapMentorMissions(snapshot.MentorMissions),
                Research = MapResearch(snapshot.Research),
                Empire = MapEmpire(snapshot.Empire, h.Name),
                Decisions = MapDecisions(snapshot.Decisions)
            };

            return payload;
        }

        public static SimulationWorldSnapshot ToSimulationSnapshot(GameSavePayload payload)
        {
            if (payload is null)
            {
                throw new ArgumentNullException(nameof(payload));
            }

            HotelSaveData hd = payload.Hotel ?? throw new ArgumentException("Missing Hotel save data.", nameof(payload));
            string currency = Money.NormalizeCurrencyCode(hd.CurrencyCode);

            var hotel = Hotel.Rehydrate(
                HotelId.From(hd.Id),
                FromExternalRefDto(hd.ExternalRef),
                hd.Name,
                hd.Description,
                (hd.Location ?? new AddressSnapshot()).ToDomain(),
                hd.TimeZone,
                currency,
                new GameTime(ClampMinuteOfDay(hd.CheckInMinuteOfDay)),
                new GameTime(ClampMinuteOfDay(hd.CheckOutMinuteOfDay)),
                hd.IsTestProperty,
                hd.ImportedAtUtc,
                hd.CurrentTier,
                hd.ProfitableMonthsCount,
                hd.ConsecutiveOverdraftDays,
                hd.IsBankrupt,
                hd.BankruptcyCause,
                hd.TurnedAwayTodayCount,
                hd.TotalTurnedAwayCount,
                hd.LastCandidateRefreshDay,
                hd.StartMode,
                hd.PeakBookableRooms,
                hd.PeakReputation,
                hd.PeakRevPar,
                hd.Difficulty,
                hd.IsInsolvencyWarning,
                hd.InsolvencyRecoveryDaysRemaining,
                hd.CrisisRecoveryUntilDay,
                hd.TotalRenovationSpend);

            FloorGrid grid = RehydrateFloorGrid(payload.FloorGrid, currency);
            List<RoomType> roomTypes = RehydrateRoomTypes(payload.RoomTypes, currency);
            List<Unit> units = RehydrateUnits(payload.Units);
            List<Guest> guests = RehydrateGuests(payload.Guests, currency);
            List<Reservation> reservations = RehydrateReservations(payload.Reservations, currency);
            List<Stay> stays = RehydrateStays(payload.Stays);
            List<Employee> employees = RehydrateEmployees(payload.Employees, currency);
            List<EmployeeCandidate> candidates = RehydrateCandidates(payload.CandidatePool, currency);
            List<OperationalTask> tasks = RehydrateTasks(payload.Tasks);
            Ledger ledger = RehydrateLedger(payload.Ledger, currency);
            List<Loan> loans = RehydrateLoans(payload.Loans, currency);
            var marketing = new MarketingState(payload.Marketing?.ActiveTier ?? MarketingTier.None);
            ReputationState reputation = RehydrateReputation(payload.Reputation);
            List<MarketEvent> marketEvents = RehydrateMarketEvents(payload.MarketEvents);
            SimulationSaveSnapshot simulation = RehydrateSimulation(payload.Simulation);
            List<GuestAgentSnapshot> guestAgents = RehydrateGuestAgents(payload.GuestAgents);
            List<HotelIncident> incidents = RehydrateIncidents(payload.Incidents);
            List<NightReportRecord> nightReports = RehydrateNightReports(payload.NightReports);
            List<RoomBlueprint> roomTemplates = RehydrateRoomTemplates(payload.RoomTemplates);
            List<RivalHotelState> rivals = RehydrateRivals(payload.Rivals);
            MacroEconomyState macroEconomy = RehydrateMacroEconomy(payload.MacroEconomy);
            ComplianceState compliance = RehydrateCompliance(payload.Compliance);
            MentorMissionState mentorMissions = RehydrateMentorMissions(payload.MentorMissions);
            ResearchState research = RehydrateResearch(payload.Research);
            EmpireState empire = RehydrateEmpire(payload.Empire, hd.Name);
            ExecutiveDecisionState decisions = RehydrateDecisions(payload.Decisions);

            return new SimulationWorldSnapshot(
                hotel,
                grid,
                roomTypes,
                units,
                guests,
                reservations,
                stays,
                employees,
                candidates,
                tasks,
                ledger,
                loans,
                marketing,
                reputation,
                marketEvents,
                simulation,
                guestAgents,
                incidents,
                nightReports,
                roomTemplates,
                rivals,
                macroEconomy,
                compliance,
                mentorMissions,
                research,
                empire,
                decisions);
        }

        private static ExternalRefSaveData? ToExternalRefDto(UnitExternalRef? ext)
        {
            if (ext == null) return null;
            return new ExternalRefSaveData
            {
                ProviderName = ext.ProviderName,
                ExternalId = ext.ExternalId,
                ExternalCode = ext.ExternalCode
            };
        }

        private static UnitExternalRef? FromExternalRefDto(ExternalRefSaveData? dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.ProviderName) || string.IsNullOrWhiteSpace(dto.ExternalId))
            {
                return null;
            }

            return new UnitExternalRef(dto.ProviderName, dto.ExternalId, dto.ExternalCode);
        }

        internal static FloorGridSaveData MapFloorGrid(FloorGrid grid)
        {
            var rooms = new List<PlacedRoomSaveData>(grid.Rooms.Count);
            for (int i = 0; i < grid.Rooms.Count; i++)
            {
                PlacedRoom r = grid.Rooms[i];
                var doors = new List<DoorPlacementSaveData>(r.Doors.Count);
                for (int d = 0; d < r.Doors.Count; d++)
                {
                    DoorPlacement door = r.Doors[d];
                    doors.Add(new DoorPlacementSaveData
                    {
                        RoomEdgeTile = new GridCoordSaveData { X = door.RoomEdgeTile.X, Y = door.RoomEdgeTile.Y },
                        AdjacentTile = new GridCoordSaveData { X = door.AdjacentTile.X, Y = door.AdjacentTile.Y }
                    });
                }

                rooms.Add(new PlacedRoomSaveData
                {
                    Id = r.Id.Value,
                    Category = r.Category,
                    RoomTypeId = r.RoomTypeId?.Value,
                    LinkedUnitId = r.LinkedUnitId?.Value,
                    Bounds = new RoomRectSaveData
                    {
                        X = r.Bounds.X,
                        Y = r.Bounds.Y,
                        Width = r.Bounds.Width,
                        Height = r.Bounds.Height
                    },
                    Doors = doors,
                    BuildCostPaidAmount = r.BuildCostPaid.Amount,
                    IsConnectedToEntrance = r.IsConnectedToEntrance,
                    IsConnectedToReception = r.IsConnectedToReception,
                    WorkAnchorTile = new GridCoordSaveData { X = r.WorkAnchorTile.X, Y = r.WorkAnchorTile.Y },
                    InstalledFurnitureKeys = new List<string>(r.InstalledFurnitureKeys),
                    FloorIndex = r.FloorIndex
                });
            }

            return new FloorGridSaveData
            {
                Width = grid.Width,
                Height = grid.Height,
                ExpansionCount = grid.ExpansionCount,
                EntranceTile = new GridCoordSaveData { X = grid.EntranceTile.X, Y = grid.EntranceTile.Y },
                TopologyVersion = grid.TopologyVersion,
                UnlockedFloors = grid.UnlockedFloors,
                Rooms = rooms
            };
        }

        internal static FloorGrid RehydrateFloorGrid(FloorGridSaveData dto, string currency)
        {
            var rooms = new List<PlacedRoom>(dto.Rooms.Count);
            for (int i = 0; i < dto.Rooms.Count; i++)
            {
                PlacedRoomSaveData r = dto.Rooms[i];
                var doors = new List<DoorPlacement>(r.Doors.Count);
                for (int d = 0; d < r.Doors.Count; d++)
                {
                    DoorPlacementSaveData dp = r.Doors[d];
                    doors.Add(new DoorPlacement(
                        new GridCoord(dp.RoomEdgeTile.X, dp.RoomEdgeTile.Y),
                        new GridCoord(dp.AdjacentTile.X, dp.AdjacentTile.Y)));
                }

                rooms.Add(PlacedRoom.Rehydrate(
                    PlacedRoomId.From(r.Id),
                    r.Category,
                    r.RoomTypeId.HasValue ? RoomTypeId.From(r.RoomTypeId.Value) : (RoomTypeId?)null,
                    r.LinkedUnitId.HasValue ? UnitId.From(r.LinkedUnitId.Value) : (UnitId?)null,
                    new RoomRect(r.Bounds.X, r.Bounds.Y, r.Bounds.Width, r.Bounds.Height),
                    doors,
                    Money.Of(r.BuildCostPaidAmount, currency),
                    r.IsConnectedToEntrance,
                    r.IsConnectedToReception,
                    new GridCoord(r.WorkAnchorTile.X, r.WorkAnchorTile.Y),
                    r.InstalledFurnitureKeys,
                    r.FloorIndex ?? 0));
            }

            return FloorGrid.Rehydrate(
                dto.Width,
                dto.Height,
                dto.ExpansionCount,
                new GridCoord(dto.EntranceTile.X, dto.EntranceTile.Y),
                dto.TopologyVersion,
                rooms,
                dto.UnlockedFloors ?? 1);
        }

        internal static List<RoomTypeSaveData> MapRoomTypes(List<RoomType> roomTypes)
        {
            var list = new List<RoomTypeSaveData>(roomTypes.Count);
            for (int i = 0; i < roomTypes.Count; i++)
            {
                RoomType rt = roomTypes[i];
                list.Add(new RoomTypeSaveData
                {
                    Id = rt.Id.Value,
                    ExternalRef = ToExternalRefDto(rt.ExternalRef),
                    Code = rt.Code,
                    Name = rt.Name,
                    Description = rt.Description,
                    Archetype = rt.Archetype,
                    MaxOccupancy = rt.MaxOccupancy,
                    Rank = rt.Rank,
                    MinWidth = rt.MinSize.Width,
                    MinHeight = rt.MinSize.Height,
                    CostPerTileAmount = rt.CostPerTile.Amount,
                    FixtureKitCostAmount = rt.FixtureKitCost.Amount,
                    BaseNightlyPriceAmount = rt.BaseNightlyPrice.Amount,
                    PlayerNightlyRateAmount = rt.PlayerNightlyRate.Amount,
                    BaseQuality = rt.BaseQuality,
                    UnlockTier = rt.UnlockTier,
                    IsUnlocked = rt.IsUnlocked,
                    ImportedUnitCount = rt.ImportedUnitCount,
                    AttributeTags = new List<string>(rt.AttributeTags)
                });
            }

            return list;
        }

        internal static List<RoomType> RehydrateRoomTypes(List<RoomTypeSaveData> dtos, string currency)
        {
            var list = new List<RoomType>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                RoomTypeSaveData rt = dtos[i];
                list.Add(RoomType.Rehydrate(
                    RoomTypeId.From(rt.Id),
                    FromExternalRefDto(rt.ExternalRef),
                    rt.Code,
                    rt.Name,
                    rt.Description,
                    rt.Archetype,
                    rt.MaxOccupancy,
                    rt.Rank,
                    new RoomSizeSpec(rt.MinWidth, rt.MinHeight),
                    Money.Of(rt.CostPerTileAmount, currency),
                    Money.Of(rt.FixtureKitCostAmount, currency),
                    Money.Of(rt.BaseNightlyPriceAmount, currency),
                    Money.Of(rt.PlayerNightlyRateAmount, currency),
                    rt.BaseQuality,
                    rt.UnlockTier,
                    rt.IsUnlocked,
                    rt.ImportedUnitCount,
                    rt.AttributeTags));
            }

            return list;
        }

        internal static List<UnitSaveData> MapUnits(List<Unit> units)
        {
            var list = new List<UnitSaveData>(units.Count);
            for (int i = 0; i < units.Count; i++)
            {
                Unit u = units[i];
                list.Add(new UnitSaveData
                {
                    Id = u.Id.Value,
                    ExternalRef = ToExternalRefDto(u.ExternalRef),
                    UnitNumber = u.UnitNumber,
                    RoomTypeId = u.RoomTypeId.Value,
                    PlacedRoomId = u.PlacedRoomId?.Value,
                    MaxOccupancy = u.MaxOccupancy,
                    AttributeTags = new List<string>(u.AttributeTags),
                    Condition = u.Condition,
                    Maintenance = u.Maintenance,
                    WearLevel = u.WearLevel,
                    IsOccupied = u.IsOccupied,
                    CurrentReservationId = u.CurrentReservationId?.Value,
                    IsConnected = u.IsConnected,
                    RenovatedUntilDay = u.RenovatedUntilDay,
                    LastRenovatedOnDay = u.LastRenovatedOnDay
                });
            }

            return list;
        }

        internal static List<Unit> RehydrateUnits(List<UnitSaveData> dtos)
        {
            var list = new List<Unit>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                UnitSaveData u = dtos[i];
                list.Add(Unit.Rehydrate(
                    UnitId.From(u.Id),
                    FromExternalRefDto(u.ExternalRef),
                    u.UnitNumber,
                    RoomTypeId.From(u.RoomTypeId),
                    u.PlacedRoomId.HasValue ? PlacedRoomId.From(u.PlacedRoomId.Value) : (PlacedRoomId?)null,
                    u.MaxOccupancy,
                    u.AttributeTags,
                    u.Condition,
                    u.Maintenance,
                    u.WearLevel,
                    u.IsOccupied,
                    u.CurrentReservationId.HasValue ? ReservationId.From(u.CurrentReservationId.Value) : (ReservationId?)null,
                    u.IsConnected,
                    u.RenovatedUntilDay,
                    u.LastRenovatedOnDay));
            }

            return list;
        }

        internal static List<GuestSaveData> MapGuests(List<Guest> guests)
        {
            var list = new List<GuestSaveData>(guests.Count);
            for (int i = 0; i < guests.Count; i++)
            {
                Guest g = guests[i];
                list.Add(new GuestSaveData
                {
                    Id = g.Id.Value,
                    DisplayName = g.DisplayName,
                    Segment = g.Segment,
                    PartySize = g.PartySize,
                    DesiredStayNights = g.DesiredStayNights,
                    FairPriceBudgetAmount = g.FairPriceBudget.Amount,
                    PriceSensitivity = g.PriceSensitivity,
                    ServiceExpectation = g.ServiceExpectation,
                    Preferences = new List<string>(g.Preferences),
                    Traits = new List<GuestTrait>(g.Traits)
                });
            }

            return list;
        }

        internal static List<Guest> RehydrateGuests(List<GuestSaveData> dtos, string currency)
        {
            var list = new List<Guest>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                GuestSaveData g = dtos[i];
                list.Add(new Guest(
                    GuestId.From(g.Id),
                    g.DisplayName,
                    g.Segment,
                    g.PartySize,
                    g.DesiredStayNights,
                    Money.Of(g.FairPriceBudgetAmount, currency),
                    g.PriceSensitivity,
                    g.ServiceExpectation,
                    g.Preferences,
                    g.Traits));
            }

            return list;
        }

        internal static List<ReservationSaveData> MapReservations(List<Reservation> reservations)
        {
            var list = new List<ReservationSaveData>(reservations.Count);
            for (int i = 0; i < reservations.Count; i++)
            {
                Reservation r = reservations[i];
                var items = new List<FolioLineItemSaveData>(r.Folio.Items.Count);
                for (int f = 0; f < r.Folio.Items.Count; f++)
                {
                    FolioLineItem item = r.Folio.Items[f];
                    items.Add(new FolioLineItemSaveData
                    {
                        ItemId = item.ItemId,
                        Type = item.Type,
                        PostedAtGameMinute = item.PostedAtGameMinute,
                        Description = item.Description,
                        SignedAmount = item.SignedAmount.Amount
                    });
                }

                list.Add(new ReservationSaveData
                {
                    Id = r.Id.Value,
                    GuestId = r.GuestId.Value,
                    RoomTypeId = r.RoomTypeId.Value,
                    AssignedUnitId = r.AssignedUnitId?.Value,
                    CheckInDayIndex = r.CheckInDate.DayIndex,
                    CheckOutDayIndex = r.CheckOutDate.DayIndex,
                    PartySize = r.PartySize,
                    LockedNightlyRateAmount = r.LockedNightlyRate.Amount,
                    Status = r.Status,
                    BookedAtGameMinute = r.BookedAtGameMinute,
                    Folio = new FolioSaveData
                    {
                        CurrencyCode = r.Folio.CurrencyCode,
                        Items = items,
                        TotalPaidAmount = r.Folio.TotalPaid.Amount,
                        Status = r.Folio.Status
                    },
                    Channel = r.Channel,
                    IsCritic = r.IsCritic,
                    CriticRevealed = r.CriticRevealed,
                    StayEvents = MapStayEvents(r.StayEvents)
                });
            }

            return list;
        }

        internal static List<Reservation> RehydrateReservations(List<ReservationSaveData> dtos, string currency)
        {
            var list = new List<Reservation>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                ReservationSaveData r = dtos[i];
                string folioCurrency = string.IsNullOrWhiteSpace(r.Folio?.CurrencyCode)
                    ? currency
                    : Money.NormalizeCurrencyCode(r.Folio!.CurrencyCode);

                var folioItems = new List<FolioLineItem>(r.Folio?.Items?.Count ?? 0);
                if (r.Folio?.Items != null)
                {
                    for (int f = 0; f < r.Folio.Items.Count; f++)
                    {
                        FolioLineItemSaveData item = r.Folio.Items[f];
                        folioItems.Add(new FolioLineItem(
                            item.ItemId,
                            item.Type,
                            item.PostedAtGameMinute,
                            item.Description,
                            Money.Of(item.SignedAmount, folioCurrency)));
                    }
                }

                LocalFolio folio = LocalFolio.Rehydrate(
                    folioCurrency,
                    folioItems,
                    Money.Of(r.Folio?.TotalPaidAmount ?? 0m, folioCurrency),
                    r.Folio?.Status ?? FolioStatus.Open);

                list.Add(Reservation.Rehydrate(
                    ReservationId.From(r.Id),
                    GuestId.From(r.GuestId),
                    RoomTypeId.From(r.RoomTypeId),
                    r.AssignedUnitId.HasValue ? UnitId.From(r.AssignedUnitId.Value) : (UnitId?)null,
                    new GameDate(r.CheckInDayIndex),
                    new GameDate(r.CheckOutDayIndex),
                    r.PartySize,
                    Money.Of(r.LockedNightlyRateAmount, currency),
                    r.Status,
                    r.BookedAtGameMinute,
                    folio,
                    r.Channel,
                    r.IsCritic,
                    r.CriticRevealed,
                    RehydrateStayEvents(r.StayEvents)));
            }

            return list;
        }

        internal static List<StaySaveData> MapStays(List<Stay> stays)
        {
            var list = new List<StaySaveData>(stays.Count);
            for (int i = 0; i < stays.Count; i++)
            {
                Stay s = stays[i];
                list.Add(new StaySaveData
                {
                    Id = s.Id.Value,
                    ReservationId = s.ReservationId.Value,
                    UnitId = s.UnitId.Value,
                    ActualCheckInMinute = s.ActualCheckInMinute,
                    ActualCheckOutMinute = s.ActualCheckOutMinute,
                    CheckInWaitMinutes = s.CheckInWaitMinutes,
                    ExperiencedUnreadyRoomDelay = s.ExperiencedUnreadyRoomDelay,
                    ConditionAtCheckIn = s.ConditionAtCheckIn,
                    FinalSatisfactionScore = s.FinalSatisfactionScore,
                    Breakdown = s.Breakdown.HasValue
                        ? ToBreakdownDto(s.Breakdown.Value)
                        : null
                });
            }

            return list;
        }

        internal static List<Stay> RehydrateStays(List<StaySaveData> dtos)
        {
            var list = new List<Stay>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                StaySaveData s = dtos[i];
                list.Add(Stay.Rehydrate(
                    StayId.From(s.Id),
                    ReservationId.From(s.ReservationId),
                    UnitId.From(s.UnitId),
                    s.ActualCheckInMinute,
                    s.ActualCheckOutMinute,
                    s.CheckInWaitMinutes,
                    s.ExperiencedUnreadyRoomDelay,
                    s.ConditionAtCheckIn,
                    s.FinalSatisfactionScore,
                    s.Breakdown != null ? FromBreakdownDto(s.Breakdown) : (SatisfactionBreakdown?)null));
            }

            return list;
        }

        internal static List<EmployeeSaveData> MapEmployees(List<Employee> employees)
        {
            var list = new List<EmployeeSaveData>(employees.Count);
            for (int i = 0; i < employees.Count; i++)
            {
                Employee e = employees[i];
                list.Add(new EmployeeSaveData
                {
                    Id = e.Id.Value,
                    DisplayName = e.DisplayName,
                    Role = e.Role,
                    Skill = e.Skill,
                    Morale = e.Morale,
                    Fatigue = e.Fatigue,
                    MonthlySalaryAmount = e.MonthlySalary.Amount,
                    ConsecutiveLowMoraleDays = e.ConsecutiveLowMoraleDays,
                    LowMoraleWarningIssued = e.LowMoraleWarningIssued,
                    ShiftStartMinuteOfDay = e.ShiftStartMinuteOfDay,
                    ShiftDurationMinutes = e.ShiftDurationMinutes,
                    State = e.State,
                    CurrentTile = new GridCoordSaveData { X = e.CurrentTile.X, Y = e.CurrentTile.Y },
                    MoveProgress = e.MoveProgress,
                    CurrentTaskId = e.CurrentTaskId?.Value,
                    BreakMinutesRemaining = e.BreakMinutesRemaining,
                    ActiveTaskSpeedMultiplier = e.ActiveTaskSpeedMultiplier,
                    ActiveTaskFatigueMultiplier = e.ActiveTaskFatigueMultiplier,
                    PoachRiskActive = e.PoachRiskActive,
                    PoachExpiresOnDay = e.PoachExpiresOnDay,
                    PoachRivalId = e.PoachRivalId,
                    PoachOfferSalary = e.PoachOfferSalary,
                    RetentionProtectedUntilDay = e.RetentionProtectedUntilDay
                });
            }

            return list;
        }

        internal static List<Employee> RehydrateEmployees(List<EmployeeSaveData> dtos, string currency)
        {
            var list = new List<Employee>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                EmployeeSaveData e = dtos[i];
                list.Add(Employee.Rehydrate(
                    EmployeeId.From(e.Id),
                    e.DisplayName,
                    e.Role,
                    e.Skill,
                    e.Morale,
                    e.Fatigue,
                    Money.Of(e.MonthlySalaryAmount, currency),
                    e.ConsecutiveLowMoraleDays,
                    e.LowMoraleWarningIssued,
                    e.ShiftStartMinuteOfDay,
                    e.ShiftDurationMinutes,
                    e.State,
                    new GridCoord(e.CurrentTile.X, e.CurrentTile.Y),
                    e.MoveProgress,
                    e.CurrentTaskId.HasValue ? TaskId.From(e.CurrentTaskId.Value) : (TaskId?)null,
                    e.BreakMinutesRemaining,
                    e.ActiveTaskSpeedMultiplier > 0f ? e.ActiveTaskSpeedMultiplier : 1.0f,
                    e.ActiveTaskFatigueMultiplier > 0f ? e.ActiveTaskFatigueMultiplier : 1.0f,
                    e.PoachRiskActive,
                    e.PoachExpiresOnDay,
                    e.PoachRivalId,
                    e.PoachOfferSalary,
                    e.RetentionProtectedUntilDay));
            }

            return list;
        }

        private static List<EmployeeCandidateSaveData> MapCandidates(List<EmployeeCandidate> candidates)
        {
            var list = new List<EmployeeCandidateSaveData>(candidates.Count);
            for (int i = 0; i < candidates.Count; i++)
            {
                EmployeeCandidate c = candidates[i];
                list.Add(new EmployeeCandidateSaveData
                {
                    CandidateId = c.CandidateId,
                    DisplayName = c.DisplayName,
                    Role = c.Role,
                    Skill = c.Skill,
                    MonthlySalaryAmount = c.MonthlySalary.Amount
                });
            }

            return list;
        }

        private static List<EmployeeCandidate> RehydrateCandidates(List<EmployeeCandidateSaveData> dtos, string currency)
        {
            var list = new List<EmployeeCandidate>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                EmployeeCandidateSaveData c = dtos[i];
                list.Add(new EmployeeCandidate(
                    c.CandidateId,
                    c.DisplayName,
                    c.Role,
                    c.Skill,
                    Money.Of(c.MonthlySalaryAmount, currency)));
            }

            return list;
        }

        internal static List<OperationalTaskSaveData> MapTasks(List<OperationalTask> tasks)
        {
            var list = new List<OperationalTaskSaveData>(tasks.Count);
            for (int i = 0; i < tasks.Count; i++)
            {
                OperationalTask t = tasks[i];
                list.Add(new OperationalTaskSaveData
                {
                    Id = t.Id.Value,
                    Type = t.Type,
                    RequiredRole = t.RequiredRole,
                    Priority = t.Priority,
                    TargetPlacedRoomId = t.TargetPlacedRoomId?.Value,
                    TargetUnitId = t.TargetUnitId?.Value,
                    TargetReservationId = t.TargetReservationId?.Value,
                    AssignedEmployeeId = t.AssignedEmployeeId?.Value,
                    BaseDurationMinutes = t.BaseDurationMinutes,
                    RemainingWorkMinutes = t.RemainingWorkMinutes,
                    Status = t.Status,
                    CreatedAtGameMinute = t.CreatedAtGameMinute,
                    CompletedAtGameMinute = t.CompletedAtGameMinute
                });
            }

            return list;
        }

        internal static List<OperationalTask> RehydrateTasks(List<OperationalTaskSaveData> dtos)
        {
            var list = new List<OperationalTask>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                OperationalTaskSaveData t = dtos[i];
                list.Add(OperationalTask.Rehydrate(
                    TaskId.From(t.Id),
                    t.Type,
                    t.RequiredRole,
                    t.Priority,
                    t.TargetPlacedRoomId.HasValue ? PlacedRoomId.From(t.TargetPlacedRoomId.Value) : (PlacedRoomId?)null,
                    t.TargetUnitId.HasValue ? UnitId.From(t.TargetUnitId.Value) : (UnitId?)null,
                    t.TargetReservationId.HasValue ? ReservationId.From(t.TargetReservationId.Value) : (ReservationId?)null,
                    t.AssignedEmployeeId.HasValue ? EmployeeId.From(t.AssignedEmployeeId.Value) : (EmployeeId?)null,
                    t.BaseDurationMinutes,
                    t.RemainingWorkMinutes,
                    t.Status,
                    t.CreatedAtGameMinute,
                    t.CompletedAtGameMinute));
            }

            return list;
        }

        private static LedgerSaveData MapLedger(Ledger ledger)
        {
            var txs = new List<FinancialTransactionSaveData>(ledger.Transactions.Count);
            for (int i = 0; i < ledger.Transactions.Count; i++)
            {
                FinancialTransaction tx = ledger.Transactions[i];
                txs.Add(new FinancialTransactionSaveData
                {
                    Id = tx.Id.Value,
                    GameMinute = tx.GameMinute,
                    BusinessDayIndex = tx.BusinessDay.DayIndex,
                    Category = tx.Category,
                    SignedAmount = tx.SignedAmount.Amount,
                    Description = tx.Description,
                    ReferenceId = tx.ReferenceId
                });
            }

            var snaps = new List<DailyFinancialSnapshotSaveData>(ledger.DailySnapshots.Count);
            for (int i = 0; i < ledger.DailySnapshots.Count; i++)
            {
                DailyFinancialSnapshot sn = ledger.DailySnapshots[i];
                snaps.Add(new DailyFinancialSnapshotSaveData
                {
                    DayIndex = sn.Day.DayIndex,
                    HouseCount = sn.HouseCount,
                    OutOfOrderCount = sn.OutOfOrderCount,
                    AvailableRooms = sn.AvailableRooms,
                    SoldRooms = sn.SoldRooms,
                    RoomRevenueAmount = sn.RoomRevenue.Amount,
                    OperatingExpensesAmount = sn.OperatingExpenses.Amount,
                    OperatingProfitAmount = sn.OperatingProfit.Amount,
                    CapExNetAmount = sn.CapExNet.Amount,
                    DebtServiceAmount = sn.DebtService.Amount,
                    NetCashFlowAmount = sn.NetCashFlow.Amount,
                    OccupancyPercent = sn.OccupancyPercent,
                    AdrAmount = sn.Adr.Amount,
                    RevParAmount = sn.RevPar.Amount,
                    EndingCashAmount = sn.EndingCash.Amount,
                    CashRunwayDays = sn.CashRunwayDays,
                    AncillaryRevenueAmount = sn.AncillaryRevenue.Amount,
                    GopparAmount = sn.Goppar.Amount
                });
            }

            return new LedgerSaveData
            {
                CurrencyCode = ledger.CurrencyCode,
                Transactions = txs,
                DailySnapshots = snaps
            };
        }

        private static Ledger RehydrateLedger(LedgerSaveData dto, string fallbackCurrency)
        {
            string currency = string.IsNullOrWhiteSpace(dto.CurrencyCode)
                ? fallbackCurrency
                : Money.NormalizeCurrencyCode(dto.CurrencyCode);

            var txs = new List<FinancialTransaction>(dto.Transactions.Count);
            for (int i = 0; i < dto.Transactions.Count; i++)
            {
                FinancialTransactionSaveData t = dto.Transactions[i];
                txs.Add(new FinancialTransaction(
                    TransactionId.From(t.Id),
                    t.GameMinute,
                    new GameDate(t.BusinessDayIndex),
                    t.Category,
                    Money.Of(t.SignedAmount, currency),
                    t.Description,
                    t.ReferenceId));
            }

            var snaps = new List<DailyFinancialSnapshot>(dto.DailySnapshots.Count);
            for (int i = 0; i < dto.DailySnapshots.Count; i++)
            {
                DailyFinancialSnapshotSaveData s = dto.DailySnapshots[i];
                snaps.Add(new DailyFinancialSnapshot(
                    new GameDate(s.DayIndex),
                    s.HouseCount,
                    s.OutOfOrderCount,
                    s.AvailableRooms,
                    s.SoldRooms,
                    Money.Of(s.RoomRevenueAmount, currency),
                    Money.Of(s.OperatingExpensesAmount, currency),
                    Money.Of(s.OperatingProfitAmount, currency),
                    Money.Of(s.CapExNetAmount, currency),
                    Money.Of(s.DebtServiceAmount, currency),
                    Money.Of(s.NetCashFlowAmount, currency),
                    s.OccupancyPercent,
                    Money.Of(s.AdrAmount, currency),
                    Money.Of(s.RevParAmount, currency),
                    Money.Of(s.EndingCashAmount, currency),
                    s.CashRunwayDays,
                    Money.Of(s.AncillaryRevenueAmount, currency),
                    s.GopparAmount.HasValue ? Money.Of(s.GopparAmount.Value, currency) : (Money?)null));
            }

            return Ledger.Rehydrate(currency, txs, snaps);
        }

        private static List<LoanSaveData> MapLoans(List<Loan> loans)
        {
            var list = new List<LoanSaveData>(loans.Count);
            for (int i = 0; i < loans.Count; i++)
            {
                Loan l = loans[i];
                list.Add(new LoanSaveData
                {
                    Id = l.Id.Value,
                    Tier = l.Tier,
                    OriginalPrincipalAmount = l.OriginalPrincipal.Amount,
                    RemainingPrincipalAmount = l.RemainingPrincipal.Amount,
                    MonthlyInterestRate = l.MonthlyInterestRate,
                    TermMonths = l.TermMonths,
                    RemainingMonths = l.RemainingMonths,
                    OriginatedOnDayIndex = l.OriginatedOnDay.DayIndex,
                    ScheduledMonthlyPrincipalAmount = l.ScheduledMonthlyPrincipal.Amount
                });
            }

            return list;
        }

        private static List<Loan> RehydrateLoans(List<LoanSaveData> dtos, string currency)
        {
            var list = new List<Loan>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                LoanSaveData l = dtos[i];
                list.Add(Loan.Rehydrate(
                    LoanId.From(l.Id),
                    l.Tier,
                    Money.Of(l.OriginalPrincipalAmount, currency),
                    Money.Of(l.RemainingPrincipalAmount, currency),
                    l.MonthlyInterestRate,
                    l.TermMonths,
                    l.RemainingMonths,
                    new GameDate(l.OriginatedOnDayIndex),
                    Money.Of(l.ScheduledMonthlyPrincipalAmount, currency)));
            }

            return list;
        }

        private static ReputationSaveData MapReputation(ReputationState reputation)
        {
            var reviews = new List<GuestReviewSaveData>(reputation.Reviews.Count);
            for (int i = 0; i < reputation.Reviews.Count; i++)
            {
                GuestReview r = reputation.Reviews[i];
                reviews.Add(new GuestReviewSaveData
                {
                    Id = r.Id.Value,
                    ReservationId = r.ReservationId.Value,
                    DayIndex = r.Day.DayIndex,
                    Segment = r.Segment,
                    OverallScore = r.OverallScore,
                    Breakdown = ToBreakdownDto(r.Breakdown),
                    Headline = r.Headline,
                    BodyTemplateKey = r.BodyTemplateKey,
                    BodyRendered = r.BodyRendered,
                    PositiveDrivers = new List<string>(r.PositiveDrivers),
                    NegativeDrivers = new List<string>(r.NegativeDrivers),
                    IsCriticReview = r.IsCriticReview
                });
            }

            return new ReputationSaveData
            {
                Score = reputation.Score,
                Reviews = reviews
            };
        }

        private static ReputationState RehydrateReputation(ReputationSaveData dto)
        {
            var reviews = new List<GuestReview>(dto.Reviews.Count);
            for (int i = 0; i < dto.Reviews.Count; i++)
            {
                GuestReviewSaveData r = dto.Reviews[i];
                reviews.Add(new GuestReview(
                    ReviewId.From(r.Id),
                    ReservationId.From(r.ReservationId),
                    new GameDate(r.DayIndex),
                    r.Segment,
                    r.OverallScore,
                    FromBreakdownDto(r.Breakdown ?? new SatisfactionBreakdownSaveData()),
                    r.Headline,
                    r.BodyTemplateKey,
                    r.BodyRendered,
                    r.PositiveDrivers,
                    r.NegativeDrivers,
                    r.IsCriticReview));
            }

            return ReputationState.Rehydrate(dto.Score, reviews);
        }

        private static List<MarketEventSaveData> MapMarketEvents(List<MarketEvent> events)
        {
            var list = new List<MarketEventSaveData>(events.Count);
            for (int i = 0; i < events.Count; i++)
            {
                MarketEvent ev = events[i];
                list.Add(new MarketEventSaveData
                {
                    Id = ev.Id.Value,
                    Name = ev.Name,
                    StartDayIndex = ev.StartDate.DayIndex,
                    EndDayIndex = ev.EndDate.DayIndex,
                    DemandMultiplier = ev.DemandMultiplier,
                    AffectedSegments = new List<GuestSegment>(ev.AffectedSegments)
                });
            }

            return list;
        }

        private static List<MarketEvent> RehydrateMarketEvents(List<MarketEventSaveData> dtos)
        {
            var list = new List<MarketEvent>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                MarketEventSaveData ev = dtos[i];
                list.Add(new MarketEvent(
                    EventId.From(ev.Id),
                    ev.Name,
                    new GameDate(ev.StartDayIndex),
                    new GameDate(ev.EndDayIndex),
                    ev.DemandMultiplier,
                    ev.AffectedSegments));
            }

            return list;
        }

        private static SimulationSaveData MapSimulation(SimulationSaveSnapshot sim)
        {
            var rng = new Dictionary<string, RngStreamSaveData>(sim.RngStreams.Count, StringComparer.Ordinal);
            foreach (KeyValuePair<string, RngStreamSnapshot> kvp in sim.RngStreams)
            {
                rng[kvp.Key] = new RngStreamSaveData
                {
                    State = kvp.Value.State,
                    Increment = kvp.Value.Increment
                };
            }

            var events = new List<ScheduledEventSaveData>(sim.ScheduledEvents.Count);
            for (int i = 0; i < sim.ScheduledEvents.Count; i++)
            {
                ScheduledEventSnapshot ev = sim.ScheduledEvents[i];
                events.Add(new ScheduledEventSaveData
                {
                    ExecuteAtGameMinute = ev.ExecuteAtGameMinute,
                    SequenceId = ev.SequenceId,
                    EventType = ev.EventType,
                    ReferenceId = ev.ReferenceId,
                    IntPayload = ev.IntPayload,
                    StringPayload = ev.StringPayload
                });
            }

            return new SimulationSaveData
            {
                TotalGameMinutes = sim.TotalGameMinutes,
                Speed = sim.Speed,
                NextEventSequenceId = sim.NextEventSequenceId,
                RngStreams = rng,
                ScheduledEvents = events,
                StaffPolicy = new StaffPolicySaveData
                {
                    BreakFatigueThreshold = sim.StaffPolicy?.BreakFatigueThreshold ?? 75f,
                    PressureLevel = sim.StaffPolicy?.PressureLevel ?? StaffPressureLevel.Normal,
                    AutoBreakEnabled = sim.StaffPolicy?.AutoBreakEnabled ?? true
                },
                OtaSharePercent = sim.OtaSharePercent,
                PrestigePoints = sim.PrestigePoints,
                NextCriticSpawnDay = sim.NextCriticSpawnDay,
                NextIncidentSpawnMinute = sim.NextIncidentSpawnMinute,
                CheckInsToday = sim.CheckInsToday,
                CheckOutsToday = sim.CheckOutsToday,
                CriticVisitsToday = sim.CriticVisitsToday,
                IncidentsResolvedToday = sim.IncidentsResolvedToday,
                IncidentsEscalatedToday = sim.IncidentsEscalatedToday,
                SatisfactionSumToday = sim.SatisfactionSumToday,
                SatisfactionCountToday = sim.SatisfactionCountToday,
                PositiveDriverCountsToday = sim.PositiveDriverCountsToday != null
                    ? new Dictionary<string, int>(sim.PositiveDriverCountsToday, StringComparer.Ordinal)
                    : new Dictionary<string, int>(StringComparer.Ordinal),
                NegativeDriverCountsToday = sim.NegativeDriverCountsToday != null
                    ? new Dictionary<string, int>(sim.NegativeDriverCountsToday, StringComparer.Ordinal)
                    : new Dictionary<string, int>(StringComparer.Ordinal)
            };
        }

        private static SimulationSaveSnapshot RehydrateSimulation(SimulationSaveData dto)
        {
            var rng = new Dictionary<string, RngStreamSnapshot>(dto.RngStreams.Count, StringComparer.Ordinal);
            foreach (KeyValuePair<string, RngStreamSaveData> kvp in dto.RngStreams)
            {
                rng[kvp.Key] = new RngStreamSnapshot
                {
                    State = kvp.Value.State,
                    Increment = kvp.Value.Increment
                };
            }

            var events = new List<ScheduledEventSnapshot>(dto.ScheduledEvents.Count);
            for (int i = 0; i < dto.ScheduledEvents.Count; i++)
            {
                ScheduledEventSaveData ev = dto.ScheduledEvents[i];
                events.Add(new ScheduledEventSnapshot
                {
                    ExecuteAtGameMinute = ev.ExecuteAtGameMinute,
                    SequenceId = ev.SequenceId,
                    EventType = ev.EventType,
                    ReferenceId = ev.ReferenceId,
                    IntPayload = ev.IntPayload,
                    StringPayload = ev.StringPayload
                });
            }

            return new SimulationSaveSnapshot
            {
                TotalGameMinutes = dto.TotalGameMinutes,
                Speed = dto.Speed,
                NextEventSequenceId = dto.NextEventSequenceId,
                RngStreams = rng,
                ScheduledEvents = events,
                StaffPolicy = dto.StaffPolicy != null
                    ? new StaffPolicySettings(dto.StaffPolicy.BreakFatigueThreshold, dto.StaffPolicy.PressureLevel, dto.StaffPolicy.AutoBreakEnabled)
                    : new StaffPolicySettings(),
                OtaSharePercent = dto.OtaSharePercent,
                PrestigePoints = dto.PrestigePoints,
                NextCriticSpawnDay = dto.NextCriticSpawnDay > 0 ? dto.NextCriticSpawnDay : 7,
                NextIncidentSpawnMinute = dto.NextIncidentSpawnMinute > 0 ? dto.NextIncidentSpawnMinute : 2160,
                CheckInsToday = dto.CheckInsToday,
                CheckOutsToday = dto.CheckOutsToday,
                CriticVisitsToday = dto.CriticVisitsToday,
                IncidentsResolvedToday = dto.IncidentsResolvedToday,
                IncidentsEscalatedToday = dto.IncidentsEscalatedToday,
                SatisfactionSumToday = dto.SatisfactionSumToday,
                SatisfactionCountToday = dto.SatisfactionCountToday,
                PositiveDriverCountsToday = dto.PositiveDriverCountsToday != null
                    ? new Dictionary<string, int>(dto.PositiveDriverCountsToday, StringComparer.Ordinal)
                    : new Dictionary<string, int>(StringComparer.Ordinal),
                NegativeDriverCountsToday = dto.NegativeDriverCountsToday != null
                    ? new Dictionary<string, int>(dto.NegativeDriverCountsToday, StringComparer.Ordinal)
                    : new Dictionary<string, int>(StringComparer.Ordinal)
            };
        }

        private static SatisfactionBreakdownSaveData ToBreakdownDto(SatisfactionBreakdown b)
        {
            return new SatisfactionBreakdownSaveData
            {
                Cleanliness = b.Cleanliness,
                RoomQuality = b.RoomQuality,
                CheckInService = b.CheckInService,
                ValueForMoney = b.ValueForMoney,
                Facilities = b.Facilities
            };
        }

        private static SatisfactionBreakdown FromBreakdownDto(SatisfactionBreakdownSaveData d)
            => new SatisfactionBreakdown(d.Cleanliness, d.RoomQuality, d.CheckInService, d.ValueForMoney, d.Facilities);

        internal static List<GuestAgentSaveData> MapGuestAgents(List<GuestAgentSnapshot>? agents)
        {
            if (agents == null || agents.Count == 0)
            {
                return new List<GuestAgentSaveData>();
            }

            var list = new List<GuestAgentSaveData>(agents.Count);
            for (int i = 0; i < agents.Count; i++)
            {
                GuestAgentSnapshot a = agents[i];
                list.Add(new GuestAgentSaveData
                {
                    ReservationId = a.ReservationId,
                    GuestId = a.GuestId,
                    DisplayName = a.DisplayName,
                    Segment = a.Segment,
                    PartySize = a.PartySize,
                    AssignedPlacedRoomId = a.AssignedPlacedRoomId,
                    AssignedUnitId = a.AssignedUnitId,
                    AssignedUnitNumber = a.AssignedUnitNumber,
                    VisualState = a.VisualState,
                    CurrentTileX = a.CurrentTileX,
                    CurrentTileY = a.CurrentTileY,
                    TargetTileX = a.TargetTileX,
                    TargetTileY = a.TargetTileY,
                    MoveProgress = a.MoveProgress,
                    MoodScore = a.MoodScore,
                    StayNights = a.StayNights,
                    NightlyRate = a.NightlyRate,
                    StateTimerMinutes = a.StateTimerMinutes,
                    WanderCooldownMinutes = a.WanderCooldownMinutes
                });
            }

            return list;
        }

        internal static List<GuestAgentSnapshot> RehydrateGuestAgents(List<GuestAgentSaveData>? dtos)
        {
            if (dtos == null || dtos.Count == 0)
            {
                return new List<GuestAgentSnapshot>();
            }

            var list = new List<GuestAgentSnapshot>(dtos.Count);
            for (int i = 0; i < dtos.Count; i++)
            {
                GuestAgentSaveData d = dtos[i];
                list.Add(new GuestAgentSnapshot
                {
                    ReservationId = d.ReservationId,
                    GuestId = d.GuestId,
                    DisplayName = d.DisplayName,
                    Segment = d.Segment,
                    PartySize = d.PartySize,
                    AssignedPlacedRoomId = d.AssignedPlacedRoomId,
                    AssignedUnitId = d.AssignedUnitId,
                    AssignedUnitNumber = d.AssignedUnitNumber,
                    VisualState = d.VisualState,
                    CurrentTileX = d.CurrentTileX,
                    CurrentTileY = d.CurrentTileY,
                    TargetTileX = d.TargetTileX,
                    TargetTileY = d.TargetTileY,
                    MoveProgress = d.MoveProgress,
                    MoodScore = d.MoodScore,
                    StayNights = d.StayNights,
                    NightlyRate = d.NightlyRate,
                    StateTimerMinutes = d.StateTimerMinutes,
                    WanderCooldownMinutes = d.WanderCooldownMinutes
                });
            }

            return list;
        }

        private static List<StayEventRecordSaveData> MapStayEvents(IReadOnlyList<StayEventRecord> events)
        {
            var list = new List<StayEventRecordSaveData>(events.Count);
            for (int i = 0; i < events.Count; i++)
            {
                StayEventRecord ev = events[i];
                list.Add(new StayEventRecordSaveData
                {
                    GameMinute = ev.GameMinute,
                    Code = ev.Code,
                    Delta = ev.Delta,
                    Detail = ev.Detail
                });
            }
            return list;
        }

        private static List<StayEventRecord> RehydrateStayEvents(List<StayEventRecordSaveData>? dtos)
        {
            var list = new List<StayEventRecord>(dtos?.Count ?? 0);
            if (dtos == null) return list;
            for (int i = 0; i < dtos.Count; i++)
            {
                StayEventRecordSaveData d = dtos[i];
                list.Add(new StayEventRecord(d.GameMinute, d.Code, d.Delta, d.Detail));
            }
            return list;
        }

        internal static List<HotelIncidentSaveData> MapIncidents(List<HotelIncident>? incidents)
        {
            var list = new List<HotelIncidentSaveData>(incidents?.Count ?? 0);
            if (incidents == null) return list;
            for (int i = 0; i < incidents.Count; i++)
            {
                HotelIncident inc = incidents[i];
                list.Add(new HotelIncidentSaveData
                {
                    Id = inc.Id,
                    Type = inc.Type,
                    TargetPlacedRoomId = inc.TargetPlacedRoomId?.Value,
                    TargetUnitId = inc.TargetUnitId?.Value,
                    TargetReservationId = inc.TargetReservationId?.Value,
                    CreatedAtGameMinute = inc.CreatedAtGameMinute,
                    EscalationDeadlineGameMinute = inc.EscalationDeadlineGameMinute,
                    Severity = inc.Severity,
                    SuggestedCompensation = inc.SuggestedCompensation,
                    Status = inc.Status,
                    ChosenResponse = inc.ChosenResponse,
                    ResolvedAtGameMinute = inc.ResolvedAtGameMinute,
                    Summary = inc.Summary
                });
            }
            return list;
        }

        internal static List<HotelIncident> RehydrateIncidents(List<HotelIncidentSaveData>? dtos)
        {
            var list = new List<HotelIncident>(dtos?.Count ?? 0);
            if (dtos == null) return list;
            for (int i = 0; i < dtos.Count; i++)
            {
                HotelIncidentSaveData d = dtos[i];
                list.Add(HotelIncident.Rehydrate(
                    d.Id,
                    d.Type,
                    d.TargetPlacedRoomId.HasValue ? PlacedRoomId.From(d.TargetPlacedRoomId.Value) : (PlacedRoomId?)null,
                    d.TargetUnitId.HasValue ? UnitId.From(d.TargetUnitId.Value) : (UnitId?)null,
                    d.TargetReservationId.HasValue ? ReservationId.From(d.TargetReservationId.Value) : (ReservationId?)null,
                    d.CreatedAtGameMinute,
                    d.EscalationDeadlineGameMinute,
                    d.Severity,
                    d.SuggestedCompensation,
                    d.Status,
                    d.ChosenResponse,
                    d.ResolvedAtGameMinute,
                    d.Summary));
            }
            return list;
        }

        private static List<NightReportSaveData> MapNightReports(List<NightReportRecord>? reports)
        {
            var list = new List<NightReportSaveData>(reports?.Count ?? 0);
            if (reports == null) return list;
            for (int i = 0; i < reports.Count; i++)
            {
                NightReportRecord r = reports[i];
                list.Add(new NightReportSaveData
                {
                    DayNumber = r.DayNumber,
                    OccupancyPercent = r.OccupancyPercent,
                    Adr = r.Adr,
                    RevPar = r.RevPar,
                    Goppar = r.Goppar,
                    Revenue = r.Revenue,
                    Expenses = r.Expenses,
                    NetProfit = r.NetProfit,
                    CheckIns = r.CheckIns,
                    CheckOuts = r.CheckOuts,
                    AvgSatisfaction = r.AvgSatisfaction,
                    CriticVisits = r.CriticVisits,
                    IncidentsResolved = r.IncidentsResolved,
                    IncidentsEscalated = r.IncidentsEscalated,
                    TopPositiveDriver = r.TopPositiveDriver,
                    TopNegativeDriver = r.TopNegativeDriver,
                    SuggestedTip = r.SuggestedTip,
                    DailyRent = r.DailyRent,
                    DailyUtilities = r.DailyUtilities,
                    DailyPropertyTaxAccrual = r.DailyPropertyTaxAccrual,
                    DailyInterest = r.DailyInterest,
                    DailyInspectionFines = r.DailyInspectionFines,
                    InsolvencyWarningActive = r.InsolvencyWarningActive,
                    InsolvencyDaysRemaining = r.InsolvencyDaysRemaining,
                    EconomicPhase = r.EconomicPhase
                });
            }
            return list;
        }

        private static List<NightReportRecord> RehydrateNightReports(List<NightReportSaveData>? dtos)
        {
            var list = new List<NightReportRecord>(dtos?.Count ?? 0);
            if (dtos == null) return list;
            for (int i = 0; i < dtos.Count; i++)
            {
                NightReportSaveData d = dtos[i];
                list.Add(new NightReportRecord(
                    d.DayNumber,
                    d.OccupancyPercent,
                    d.Adr,
                    d.RevPar,
                    d.Goppar,
                    d.Revenue,
                    d.Expenses,
                    d.NetProfit,
                    d.CheckIns,
                    d.CheckOuts,
                    d.AvgSatisfaction,
                    d.CriticVisits,
                    d.IncidentsResolved,
                    d.IncidentsEscalated,
                    d.TopPositiveDriver,
                    d.TopNegativeDriver,
                    d.SuggestedTip,
                    d.DailyRent,
                    d.DailyUtilities,
                    d.DailyPropertyTaxAccrual,
                    d.DailyInterest,
                    d.DailyInspectionFines,
                    d.InsolvencyWarningActive,
                    d.InsolvencyDaysRemaining,
                    d.EconomicPhase));
            }
            return list;
        }

        private static List<RoomBlueprintSaveData> MapRoomTemplates(List<RoomBlueprint>? templates)
        {
            var list = new List<RoomBlueprintSaveData>(templates?.Count ?? 0);
            if (templates == null) return list;
            for (int i = 0; i < templates.Count; i++)
            {
                RoomBlueprint t = templates[i];
                list.Add(new RoomBlueprintSaveData
                {
                    Id = t.Id,
                    Name = t.Name,
                    Category = t.Category,
                    RoomTypeId = t.RoomTypeId?.Value,
                    Width = t.Width,
                    Height = t.Height,
                    InstalledFurnitureKeys = new List<string>(t.InstalledFurnitureKeys),
                    EstimatedCost = t.EstimatedCost
                });
            }
            return list;
        }

        private static List<RoomBlueprint> RehydrateRoomTemplates(List<RoomBlueprintSaveData>? dtos)
        {
            var list = new List<RoomBlueprint>(dtos?.Count ?? 0);
            if (dtos == null) return list;
            for (int i = 0; i < dtos.Count; i++)
            {
                RoomBlueprintSaveData d = dtos[i];
                list.Add(new RoomBlueprint(
                    d.Id,
                    d.Name,
                    d.Category,
                    d.RoomTypeId.HasValue ? RoomTypeId.From(d.RoomTypeId.Value) : (RoomTypeId?)null,
                    d.Width,
                    d.Height,
                    d.InstalledFurnitureKeys,
                    d.EstimatedCost));
            }
            return list;
        }

        internal static List<RivalHotelSaveData> MapRivals(List<RivalHotelState>? rivals)
        {
            var list = new List<RivalHotelSaveData>(rivals?.Count ?? 0);
            if (rivals == null) return list;
            for (int i = 0; i < rivals.Count; i++)
            {
                RivalHotelState r = rivals[i];
                var actions = new List<RivalActionSaveData>(r.RecentActions.Count);
                for (int a = 0; a < r.RecentActions.Count; a++)
                {
                    RivalActionRecord rec = r.RecentActions[a];
                    actions.Add(new RivalActionSaveData
                    {
                        Kind = rec.Kind,
                        OccurredOnDay = rec.OccurredOnDay,
                        Magnitude = rec.Magnitude,
                        DurationDays = rec.DurationDays,
                        TargetEmployeeId = rec.TargetEmployeeId,
                        PublicDescription = rec.PublicDescription
                    });
                }

                list.Add(new RivalHotelSaveData
                {
                    Id = r.Id,
                    Name = r.Name,
                    Archetype = r.Archetype,
                    Stars = r.Stars,
                    BaseRate = r.BaseRate,
                    CurrentRate = r.CurrentRate,
                    OperatingCostFloor = r.OperatingCostFloor,
                    Occupancy = r.Occupancy,
                    MarketShare = r.MarketShare,
                    MarketingBudget = r.MarketingBudget,
                    PricingAggressiveness = r.PricingAggressiveness,
                    ActiveAction = r.ActiveAction,
                    ActiveActionUntilDay = r.ActiveActionUntilDay,
                    ActiveActionMagnitude = r.ActiveActionMagnitude,
                    PlayerCounterPromoUntilDay = r.PlayerCounterPromoUntilDay,
                    LastMatchedOnDay = r.LastMatchedOnDay,
                    CooldownUntilDay = r.CooldownUntilDay,
                    RecentActions = actions
                });
            }
            return list;
        }

        internal static List<RivalHotelState> RehydrateRivals(List<RivalHotelSaveData>? dtos)
        {
            var list = new List<RivalHotelState>(dtos?.Count ?? 0);
            if (dtos == null) return list;
            for (int i = 0; i < dtos.Count; i++)
            {
                RivalHotelSaveData d = dtos[i];
                var actions = new List<RivalActionRecord>(d.RecentActions?.Count ?? 0);
                if (d.RecentActions != null)
                {
                    for (int a = 0; a < d.RecentActions.Count; a++)
                    {
                        RivalActionSaveData ad = d.RecentActions[a];
                        actions.Add(new RivalActionRecord(
                            ad.Kind, ad.OccurredOnDay, ad.Magnitude, ad.DurationDays, ad.PublicDescription, ad.TargetEmployeeId));
                    }
                }

                list.Add(RivalHotelState.Rehydrate(
                    d.Id, d.Name, d.Archetype, d.Stars, d.BaseRate, d.CurrentRate, d.OperatingCostFloor,
                    d.Occupancy, d.MarketShare, d.MarketingBudget, d.PricingAggressiveness,
                    d.ActiveAction, d.ActiveActionUntilDay, d.ActiveActionMagnitude,
                    d.PlayerCounterPromoUntilDay, d.LastMatchedOnDay, d.CooldownUntilDay, actions));
            }
            return list;
        }

        private static MacroEconomySaveData MapMacroEconomy(MacroEconomyState? macro)
        {
            MacroEconomyState m = macro ?? new MacroEconomyState();
            return new MacroEconomySaveData
            {
                Phase = m.Phase,
                LaggedDemandIndex = m.LaggedDemandIndex,
                WeeksInPhase = m.WeeksInPhase,
                LastUpdatedWeekIndex = m.LastUpdatedWeekIndex
            };
        }

        private static MacroEconomyState RehydrateMacroEconomy(MacroEconomySaveData? dto)
        {
            if (dto == null) return new MacroEconomyState();
            return MacroEconomyState.Rehydrate(dto.Phase, dto.LaggedDemandIndex, dto.WeeksInPhase, dto.LastUpdatedWeekIndex);
        }

        private static ComplianceSaveData MapCompliance(ComplianceState? compliance)
        {
            ComplianceState c = compliance ?? new ComplianceState();
            var violations = new List<ComplianceViolationSaveData>(c.Violations.Count);
            for (int i = 0; i < c.Violations.Count; i++)
            {
                ComplianceViolation v = c.Violations[i];
                violations.Add(new ComplianceViolationSaveData
                {
                    Id = v.Id,
                    Type = v.Type,
                    Severity = v.Severity,
                    DailyFineRate = v.DailyFineRate,
                    IssuedOnDay = v.IssuedOnDay,
                    DaysOpen = v.DaysOpen,
                    Reason = v.Reason,
                    IsResolved = v.IsResolved,
                    ResolvedOnDay = v.ResolvedOnDay
                });
            }

            var history = new List<InspectionRecordSaveData>(c.History.Count);
            for (int i = 0; i < c.History.Count; i++)
            {
                InspectionRecord h = c.History[i];
                history.Add(new InspectionRecordSaveData
                {
                    Id = h.Id,
                    DayIndex = h.DayIndex,
                    Type = h.Type,
                    Score = h.Score,
                    Passed = h.Passed,
                    Summary = h.Summary
                });
            }

            return new ComplianceSaveData
            {
                NextInspectionDayIndex = c.NextInspectionDayIndex,
                NextInspectionType = c.NextInspectionType,
                LastInspectionScore = c.LastInspectionScore,
                LastInspectionDayIndex = c.LastInspectionDayIndex,
                Violations = violations,
                History = history
            };
        }

        private static ComplianceState RehydrateCompliance(ComplianceSaveData? dto)
        {
            if (dto == null) return new ComplianceState();
            var c = new ComplianceState
            {
                NextInspectionDayIndex = dto.NextInspectionDayIndex > 0 ? dto.NextInspectionDayIndex : 20,
                NextInspectionType = dto.NextInspectionType,
                LastInspectionScore = dto.LastInspectionScore,
                LastInspectionDayIndex = dto.LastInspectionDayIndex
            };

            var violations = new List<ComplianceViolation>(dto.Violations?.Count ?? 0);
            if (dto.Violations != null)
            {
                for (int i = 0; i < dto.Violations.Count; i++)
                {
                    ComplianceViolationSaveData v = dto.Violations[i];
                    violations.Add(ComplianceViolation.Rehydrate(
                        v.Id, v.Type, v.Severity, v.DailyFineRate, v.IssuedOnDay, v.DaysOpen, v.Reason, v.IsResolved, v.ResolvedOnDay));
                }
            }

            var history = new List<InspectionRecord>(dto.History?.Count ?? 0);
            if (dto.History != null)
            {
                for (int i = 0; i < dto.History.Count; i++)
                {
                    InspectionRecordSaveData h = dto.History[i];
                    history.Add(new InspectionRecord(h.Id, h.DayIndex, h.Type, h.Score, h.Passed, h.Summary));
                }
            }

            c.ReplaceState(violations, history);
            return c;
        }

        private static MentorMissionSaveData MapMentorMissions(MentorMissionState? state)
        {
            MentorMissionState s = state ?? new MentorMissionState();
            return new MentorMissionSaveData
            {
                TotalCheckIns = s.TotalCheckIns,
                TotalCheckOuts = s.TotalCheckOuts,
                TotalIncidentsResolved = s.TotalIncidentsResolved,
                CompletedMissionIds = new List<string>(s.CompletedMissionIds),
                ClaimedMissionIds = new List<string>(s.ClaimedMissionIds)
            };
        }

        private static MentorMissionState RehydrateMentorMissions(MentorMissionSaveData? dto)
        {
            var state = new MentorMissionState();
            if (dto != null)
            {
                state.Restore(
                    dto.TotalCheckIns,
                    dto.TotalCheckOuts,
                    dto.TotalIncidentsResolved,
                    dto.CompletedMissionIds,
                    dto.ClaimedMissionIds);
            }

            return state;
        }

        private static ResearchSaveDto MapResearch(ResearchState? state)
        {
            ResearchState s = state ?? new ResearchState();
            return new ResearchSaveDto
            {
                CompletedNodeIds = new List<string>(s.CompletedNodeIds),
                ActiveNodeId = s.ActiveNodeId,
                ActiveDaysProgress = s.ActiveDaysProgress,
                ActiveDaysRequired = s.ActiveDaysRequired
            };
        }

        private static ResearchState RehydrateResearch(ResearchSaveDto? dto)
        {
            var state = new ResearchState();
            if (dto != null)
            {
                state.Restore(
                    dto.CompletedNodeIds,
                    dto.ActiveNodeId,
                    dto.ActiveDaysProgress,
                    dto.ActiveDaysRequired);
            }

            return state;
        }

        private static EmpireSaveDto MapEmpire(EmpireState? state, string fallbackHotelName)
        {
            EmpireState s = state != null ? state.Clone() : new EmpireState();
            s.EnsureStarterBranch(fallbackHotelName);
            var branches = new List<OwnedHotelBranchSaveDto>(s.Branches.Count);
            for (int i = 0; i < s.Branches.Count; i++)
            {
                OwnedHotelBranch b = s.Branches[i];
                branches.Add(new OwnedHotelBranchSaveDto
                {
                    BranchId = b.BranchId,
                    HotelName = b.HotelName,
                    CountryCode = b.CountryCode,
                    Concept = b.Concept,
                    Level = b.Level,
                    RoomCount = b.RoomCount,
                    UnlockedFloors = b.UnlockedFloors,
                    StarRating = b.StarRating,
                    EstimatedDailyRevenue = b.EstimatedDailyRevenue,
                    EstimatedDailyProfit = b.EstimatedDailyProfit,
                    MarketSharePercent = b.MarketSharePercent,
                    LaunchedOnDay = b.LaunchedOnDay,
                    SerializedPropertyStateJson = b.SerializedPropertyStateJson
                });
            }

            return new EmpireSaveDto
            {
                ActiveBranchId = s.ActiveBranchId,
                ActiveCountryCode = s.ActiveCountryCode,
                ActiveConcept = s.ActiveConcept,
                TotalEmpireDailyProfitLastDay = s.TotalEmpireDailyProfitLastDay,
                Branches = branches
            };
        }

        private static EmpireState RehydrateEmpire(EmpireSaveDto? dto, string fallbackHotelName)
        {
            var state = new EmpireState();
            if (dto != null)
            {
                state.ActiveBranchId = string.IsNullOrWhiteSpace(dto.ActiveBranchId) ? "branch_de_hq" : dto.ActiveBranchId;
                state.ActiveCountryCode = string.IsNullOrWhiteSpace(dto.ActiveCountryCode) ? "DE" : dto.ActiveCountryCode;
                state.ActiveConcept = dto.ActiveConcept;
                state.TotalEmpireDailyProfitLastDay = dto.TotalEmpireDailyProfitLastDay;
                if (dto.Branches != null)
                {
                    for (int i = 0; i < dto.Branches.Count; i++)
                    {
                        OwnedHotelBranchSaveDto b = dto.Branches[i];
                        state.Branches.Add(new OwnedHotelBranch
                        {
                            BranchId = b.BranchId,
                            HotelName = b.HotelName,
                            CountryCode = string.IsNullOrWhiteSpace(b.CountryCode) ? "DE" : b.CountryCode,
                            Concept = b.Concept,
                            Level = Math.Max(1, b.Level),
                            RoomCount = Math.Max(0, b.RoomCount),
                            UnlockedFloors = Math.Max(1, b.UnlockedFloors),
                            StarRating = b.StarRating,
                            EstimatedDailyRevenue = b.EstimatedDailyRevenue,
                            EstimatedDailyProfit = b.EstimatedDailyProfit,
                            MarketSharePercent = b.MarketSharePercent,
                            LaunchedOnDay = b.LaunchedOnDay,
                            SerializedPropertyStateJson = b.SerializedPropertyStateJson
                        });
                    }
                }
            }

            state.EnsureStarterBranch(fallbackHotelName);
            return state;
        }

        private static ExecutiveDecisionStateSaveDto MapDecisions(ExecutiveDecisionState? state)
        {
            ExecutiveDecisionState s = state ?? new ExecutiveDecisionState();
            var items = new List<ExecutiveDecisionItemSaveDto>(s.ActiveDecisions.Count);
            for (int i = 0; i < s.ActiveDecisions.Count; i++)
            {
                ExecutiveDecisionItem d = s.ActiveDecisions[i];
                var opts = new List<ExecutiveDecisionOptionSaveDto>(d.Options.Count);
                for (int o = 0; o < d.Options.Count; o++)
                {
                    ExecutiveDecisionOption opt = d.Options[o];
                    opts.Add(new ExecutiveDecisionOptionSaveDto
                    {
                        OptionIndex = opt.OptionIndex,
                        Label = opt.Label,
                        EffectSummary = opt.EffectSummary,
                        CashDelta = opt.CashDelta,
                        ReputationDelta = opt.ReputationDelta,
                        ResearchDaysDelta = opt.ResearchDaysDelta,
                        DemandBoostDays = opt.DemandBoostDays,
                        DemandBoostMultiplier = opt.DemandBoostMultiplier,
                        StaffSkillDelta = opt.StaffSkillDelta,
                        StaffMoraleDelta = opt.StaffMoraleDelta,
                        RoomConditionDelta = opt.RoomConditionDelta
                    });
                }

                items.Add(new ExecutiveDecisionItemSaveDto
                {
                    Id = d.Id,
                    Title = d.Title,
                    Description = d.Description,
                    CategoryTag = d.CategoryTag,
                    SpawnedOnDay = d.SpawnedOnDay,
                    ExpiresOnDay = d.ExpiresOnDay,
                    IsResolved = d.IsResolved,
                    Options = opts
                });
            }

            return new ExecutiveDecisionStateSaveDto
            {
                NextDecisionDay = s.NextDecisionDay,
                DemandBoostUntilDay = s.DemandBoostUntilDay,
                ActiveDemandBoostMultiplier = s.ActiveDemandBoostMultiplier,
                TotalResolvedCount = s.TotalResolvedCount,
                ActiveDecisions = items
            };
        }

        private static ExecutiveDecisionState RehydrateDecisions(ExecutiveDecisionStateSaveDto? dto)
        {
            var state = new ExecutiveDecisionState();
            if (dto == null)
            {
                return state;
            }

            state.NextDecisionDay = dto.NextDecisionDay > 0 ? dto.NextDecisionDay : 2;
            state.DemandBoostUntilDay = dto.DemandBoostUntilDay;
            state.ActiveDemandBoostMultiplier = dto.ActiveDemandBoostMultiplier > 0f ? dto.ActiveDemandBoostMultiplier : 1.0f;
            state.TotalResolvedCount = Math.Max(0, dto.TotalResolvedCount);
            if (dto.ActiveDecisions != null)
            {
                for (int i = 0; i < dto.ActiveDecisions.Count; i++)
                {
                    ExecutiveDecisionItemSaveDto d = dto.ActiveDecisions[i];
                    var opts = new List<ExecutiveDecisionOption>(d.Options?.Count ?? 0);
                    if (d.Options != null)
                    {
                        for (int o = 0; o < d.Options.Count; o++)
                        {
                            ExecutiveDecisionOptionSaveDto opt = d.Options[o];
                            opts.Add(new ExecutiveDecisionOption
                            {
                                OptionIndex = opt.OptionIndex,
                                Label = opt.Label,
                                EffectSummary = opt.EffectSummary,
                                CashDelta = opt.CashDelta,
                                ReputationDelta = opt.ReputationDelta,
                                ResearchDaysDelta = opt.ResearchDaysDelta,
                                DemandBoostDays = opt.DemandBoostDays,
                                DemandBoostMultiplier = opt.DemandBoostMultiplier > 0f ? opt.DemandBoostMultiplier : 1.0f,
                                StaffSkillDelta = opt.StaffSkillDelta,
                                StaffMoraleDelta = opt.StaffMoraleDelta,
                                RoomConditionDelta = opt.RoomConditionDelta
                            });
                        }
                    }

                    state.ActiveDecisions.Add(new ExecutiveDecisionItem
                    {
                        Id = d.Id,
                        Title = d.Title,
                        Description = d.Description,
                        CategoryTag = d.CategoryTag,
                        SpawnedOnDay = d.SpawnedOnDay,
                        ExpiresOnDay = d.ExpiresOnDay,
                        IsResolved = d.IsResolved,
                        Options = opts
                    });
                }
            }

            return state;
        }

        internal static HotelSaveData MapHotel(Hotel h)
        {
            return new HotelSaveData
            {
                Id = h.Id.Value,
                ExternalRef = ToExternalRefDto(h.ExternalRef),
                Name = h.Name,
                Description = h.Description,
                Location = AddressSnapshot.FromDomain(h.Location),
                TimeZone = h.TimeZone,
                CurrencyCode = h.CurrencyCode,
                CheckInMinuteOfDay = h.CheckInTime.MinuteOfDay,
                CheckOutMinuteOfDay = h.CheckOutTime.MinuteOfDay,
                IsTestProperty = h.IsTestProperty,
                ImportedAtUtc = h.ImportedAtUtc,
                CurrentTier = h.CurrentTier,
                ProfitableMonthsCount = h.ProfitableMonthsCount,
                ConsecutiveOverdraftDays = h.ConsecutiveOverdraftDays,
                IsBankrupt = h.IsBankrupt,
                BankruptcyCause = h.BankruptcyCause,
                TurnedAwayTodayCount = h.TurnedAwayTodayCount,
                TotalTurnedAwayCount = h.TotalTurnedAwayCount,
                LastCandidateRefreshDay = h.LastCandidateRefreshDay,
                StartMode = h.StartMode,
                PeakBookableRooms = h.PeakBookableRooms,
                PeakReputation = h.PeakReputation,
                PeakRevPar = h.PeakRevPar,
                Difficulty = h.Difficulty,
                IsInsolvencyWarning = h.IsInsolvencyWarning,
                InsolvencyRecoveryDaysRemaining = h.InsolvencyRecoveryDaysRemaining,
                CrisisRecoveryUntilDay = h.CrisisRecoveryUntilDay,
                TotalRenovationSpend = h.TotalRenovationSpend
            };
        }

        internal static Hotel RehydrateHotel(HotelSaveData hd)
        {
            string currency = Money.NormalizeCurrencyCode(hd.CurrencyCode);
            return Hotel.Rehydrate(
                HotelId.From(hd.Id),
                FromExternalRefDto(hd.ExternalRef),
                hd.Name,
                hd.Description,
                (hd.Location ?? new AddressSnapshot()).ToDomain(),
                hd.TimeZone,
                currency,
                new GameTime(ClampMinuteOfDay(hd.CheckInMinuteOfDay)),
                new GameTime(ClampMinuteOfDay(hd.CheckOutMinuteOfDay)),
                hd.IsTestProperty,
                hd.ImportedAtUtc,
                hd.CurrentTier,
                hd.ProfitableMonthsCount,
                hd.ConsecutiveOverdraftDays,
                hd.IsBankrupt,
                hd.BankruptcyCause,
                hd.TurnedAwayTodayCount,
                hd.TotalTurnedAwayCount,
                hd.LastCandidateRefreshDay,
                hd.StartMode,
                hd.PeakBookableRooms,
                hd.PeakReputation,
                hd.PeakRevPar,
                hd.Difficulty,
                hd.IsInsolvencyWarning,
                hd.InsolvencyRecoveryDaysRemaining,
                hd.CrisisRecoveryUntilDay,
                hd.TotalRenovationSpend);
        }

        private static int ClampMinuteOfDay(int minute)
        {
            if (minute < 0) return 0;
            if (minute > GameTime.MaxMinuteOfDay) return GameTime.MaxMinuteOfDay;
            return minute;
        }
    }
}
