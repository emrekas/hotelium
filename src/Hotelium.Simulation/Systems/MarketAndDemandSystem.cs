using System;
using System.Collections.Generic;
using Hotelium.Domain.Common;
using Hotelium.Domain.Events;
using Hotelium.Domain.Guests;
using Hotelium.Domain.Market;
using Hotelium.Domain.Reservations;
using Hotelium.Domain.Rooms;
using Hotelium.Domain.World;
using Hotelium.Simulation.Scheduling;

namespace Hotelium.Simulation.Systems
{
    /// <summary>
    /// System 2: Generates daily Poisson demand across the 7 guest segments,
    /// applies price-sensitivity conversion, selects conflict-free units (INV-01),
    /// and logs turned-away counts when capacity is unavailable (FR-030..FR-033).
    /// </summary>
    public sealed class MarketAndDemandSystem : ISimulationSystem
    {
        private static readonly string[] FirstNames = new[]
        {
            "Alex", "Maya", "Lukas", "Elena", "Jonas", "Sofia", "Noah", "Clara",
            "Liam", "Hannah", "Felix", "Nora", "Daniel", "Lea", "Marco", "Emma",
            "David", "Laura", "Stefan", "Anna", "Julian", "Marie", "Robin", "Sara"
        };

        private static readonly string[] LastNames = new[]
        {
            "Weber", "Meyer", "Bauer", "Fischer", "Wagner", "Becker", "Hoffmann", "Keller",
            "Schmid", "Richter", "Klein", "Wolf", "Neumann", "Schwarz", "Braun", "Hofmann",
            "Zimmer", "Kruger", "Hartmann", "Lange", "Krause", "Werner", "Meier", "Lehmann"
        };

        private static readonly string[] PreferenceTags = new[]
        {
            "Quiet", "HighFloor", "LateCheckOut", "ExtraPillow", "StreetView", "Workspace"
        };

        public string Name => "MarketAndDemand";

        public void Tick(SimulationContext context)
        {
            var due = context.DueEvents;
            for (int i = 0; i < due.Count; i++)
            {
                ScheduledEvent ev = due[i];
                if (ev.EventType == ScheduledEventTypes.DailyDemandRoll)
                {
                    RollDailyDemand(context);
                }
                else if (ev.EventType == ScheduledEventTypes.GuestInquiryArrival)
                {
                    GuestSegment segment = ev.IntPayload.HasValue
                        ? (GuestSegment)ev.IntPayload.Value
                        : GuestSegment.Tourist;
                    ProcessInquiry(context, segment);
                }
            }
        }

        private static void RollDailyDemand(SimulationContext context)
        {
            BalanceConfig cfg = context.Config;
            GameDate today = context.CurrentDay;

            float baseDemand = cfg.BaseDemandInquiriesPerDay;
            float dowMult = cfg.DayOfWeekDemandMultipliers[today.DayOfWeek];
            float repMult = 0.5f + (context.World.Reputation.Score / 100.0f);
            float mktMult = cfg.GetMarketingTierConfig(context.World.Marketing.ActiveTier).DemandMultiplier;
            float seasonMult = ComputeEventDemandMultiplier(context.World.MarketEvents, today);

            // Wave H: Channel mix demand boost (1.0x at 50% OTA; 0.80x at 0% OTA; 1.20x at 100% OTA)
            float otaDemandMult = GetOtaDemandMultiplier(context.World.OtaSharePercent);

            // Wave H: Offline baked calendar seasonality, public holidays/fairs, and weather demand modifiers
            float calendarSeasonMult = cfg.Calendar.GetSeasonMultiplier(today.DayIndex);
            CalendarEventDefinition? activeCalEvent = cfg.Calendar.GetActiveEvent(today.DayIndex);
            float calEventMult = activeCalEvent != null ? activeCalEvent.DemandMultiplier : 1.0f;
            WeatherCondition weather = cfg.Calendar.GetWeatherForDay(today.DayIndex);
            float weatherMult = cfg.Calendar.GetWeatherDemandMultiplier(weather);

            // Wave I: Macroeconomic lagging demand index, multiplicative rival market share & inspection violation drag
            float macroMult = context.World.MacroEconomy.LaggedDemandIndex;
            float rivalShareMult = 1.0f;
            if (context.World.Rivals.Count > 0)
            {
                Domain.Market.MarketShareResult share = RivalCompetitionSystem.ComputeCurrentMarketShare(
                    context.World, cfg, today.DayIndex);
                rivalShareMult = share.DemandShareMultiplier;
            }
            int unresolvedViolations = context.World.Compliance.UnresolvedViolationCount;
            float complianceDrag = unresolvedViolations > 0
                ? Math.Max(0.75f, 1.0f - (unresolvedViolations * 0.08f))
                : 1.0f;

            CountryDefinition country = CountryMarketCatalog.GetOrDefault(context.World.Empire.ActiveCountryCode);
            HotelConceptDefinition concept = HotelConceptCatalog.Get(context.World.Empire.ActiveConcept);
            float decisionBoost = (context.World.Decisions.DemandBoostUntilDay > 0 && today.DayIndex <= context.World.Decisions.DemandBoostUntilDay)
                ? context.World.Decisions.ActiveDemandBoostMultiplier
                : 1.0f;

            double effectiveDemand = baseDemand * dowMult * repMult * mktMult * seasonMult
                                     * otaDemandMult * calendarSeasonMult * calEventMult * weatherMult
                                     * macroMult * rivalShareMult * complianceDrag
                                     * country.DemandMultiplier * concept.DemandMultiplier * decisionBoost;
            int inquiryCount = context.Random.Demand.NextPoisson(effectiveDemand);
            if (inquiryCount <= 0)
            {
                return;
            }

            long dayStart = today.ToMidnightGameMinute();
            int windowStartMin = 480;  // 08:00
            int windowEndMin = 1200;   // 20:00
            int currentMinOfDay = context.CurrentTime.MinuteOfDay;
            if (currentMinOfDay >= windowStartMin)
            {
                windowStartMin = Math.Min(windowEndMin - 1, currentMinOfDay + 1);
            }

            for (int i = 0; i < inquiryCount; i++)
            {
                GuestSegment segment = PickSegment(cfg.GuestSegments, context.Random.Demand.NextDouble());
                int arrivalMinOfDay = context.Random.Demand.NextInt(windowStartMin, windowEndMin);
                context.Schedule(
                    dayStart + arrivalMinOfDay,
                    ScheduledEventTypes.GuestInquiryArrival,
                    intPayload: (int)segment);
            }
        }

        private static void ProcessInquiry(SimulationContext context, GuestSegment segment)
        {
            var world = context.World;
            var cfg = context.Config;
            GuestSegmentConfig segCfg = FindSegmentConfig(cfg.GuestSegments, segment);

            int partySize = segCfg.MaxPartySize > segCfg.MinPartySize
                ? context.Random.Guest.NextInt(segCfg.MinPartySize, segCfg.MaxPartySize + 1)
                : Math.Max(1, segCfg.MinPartySize);

            int nights = segCfg.MaxNights > segCfg.MinNights
                ? context.Random.Guest.NextInt(segCfg.MinNights, segCfg.MaxNights + 1)
                : Math.Max(1, segCfg.MinNights);

            // Check if any bookable room exists at all (FR-033: 0 bookable rooms always increments turned-away).
            if (world.CountBookableUnits() == 0)
            {
                RecordTurnedAway(context, segment, "NoBookableRoom");
                return;
            }

            // Pick preferred room type (must be unlocked and match party size; fallback to any fitting type with bookable unit).
            RoomType? selectedType = SelectRoomTypeForInquiry(world, segCfg, partySize);
            if (selectedType == null)
            {
                RecordTurnedAway(context, segment, "NoMatchingRoomType");
                return;
            }

            // Price-sensitivity conversion check (GDD §5), boosted by guest room furniture upgrades.
            float rateBonusPct = FurnitureBonusHelper.GetAverageRateBonusPctForRoomType(world, selectedType.Id, cfg);
            CountryDefinition activeCountry = CountryMarketCatalog.GetOrDefault(world.Empire.ActiveCountryCode);
            HotelConceptDefinition activeConcept = HotelConceptCatalog.Get(world.Empire.ActiveConcept);
            decimal fairPriceAmount = selectedType.BaseNightlyPrice.Amount *
                                      (decimal)segCfg.FairPriceMultiplier *
                                      (decimal)activeCountry.AdrMultiplier *
                                      (decimal)activeConcept.AdrMultiplier *
                                      (1m + ((decimal)rateBonusPct / 100m));
            if (fairPriceAmount <= 0m) fairPriceAmount = 1m;
            float priceRatio = (float)(selectedType.PlayerNightlyRate.Amount / fairPriceAmount);

            float pBook = 1.0f - (segCfg.PriceSensitivity * (priceRatio - cfg.ElasticityOffset) * cfg.ElasticitySlope);
            if (world.Research.IsCompleted("ops_yield_ai"))
            {
                pBook += 0.08f;
            }
            if (pBook < cfg.MinBookingConversion) pBook = cfg.MinBookingConversion;
            if (pBook > cfg.MaxBookingConversion) pBook = cfg.MaxBookingConversion;

            if (context.Random.Demand.NextDouble() > pBook)
            {
                // Guest declined based on price (not a capacity bottleneck).
                return;
            }

            // Choose arrival date: same-day if before 18:00 (0 or 1 lead day), else tomorrow.
            int leadDays = context.CurrentTime.MinuteOfDay < 1080
                ? context.Random.Demand.NextInt(0, 2)
                : 1;
            GameDate checkInDate = context.CurrentDay.AddDays(leadDays);
            GameDate checkOutDate = checkInDate.AddDays(nights);

            Unit? assignedUnit = FindAvailableUnit(world, selectedType, partySize, checkInDate, checkOutDate);
            if (assignedUnit == null)
            {
                // Fallback: try any other bookable room type that accommodates partySize.
                assignedUnit = FindAnyAvailableUnit(world, partySize, checkInDate, checkOutDate);
                if (assignedUnit == null)
                {
                    RecordTurnedAway(context, segment, "FullCapacity");
                    return;
                }

                selectedType = world.GetRoomType(assignedUnit.RoomTypeId) ?? selectedType;
            }

            // Create fictional guest with deterministic trait tags (no PII — NFR-005).
            string displayName = GenerateGuestName(context);
            var prefList = new List<string>(1);
            prefList.Add(PreferenceTags[context.Random.Guest.NextInt(0, PreferenceTags.Length)]);

            var traits = new List<GuestTrait>(2);
            int traitCount = context.Random.Guest.NextInt(1, 3);
            for (int t = 0; t < traitCount; t++)
            {
                GuestTrait candidate = (GuestTrait)context.Random.Guest.NextInt(0, 6);
                if (!traits.Contains(candidate))
                {
                    traits.Add(candidate);
                }
            }

            var guest = new Guest(
                context.NextGuestId(),
                displayName,
                segment,
                partySize,
                nights,
                Money.Of(fairPriceAmount, world.Hotel.CurrencyCode),
                segCfg.PriceSensitivity,
                segCfg.ServiceExpectation,
                prefList,
                traits);
            world.AddGuest(guest);

            // Channel mix assignment (Direct 6% fee vs OTA 18% fee).
            BookingChannel channel = (context.Random.Demand.NextDouble() * 100.0 < world.OtaSharePercent)
                ? BookingChannel.Ota
                : BookingChannel.Direct;

            // Undercover critic spawning every 7–10 days once rep >= 35 or bookable rooms >= 3 (hidden until checkout!).
            bool isCritic = false;
            if (context.CurrentDay.DayIndex >= world.NextCriticSpawnDay &&
                (world.Reputation.Score >= 35f || world.CountBookableUnits() >= 3))
            {
                isCritic = true;
                world.NextCriticSpawnDay = context.CurrentDay.DayIndex + context.Random.Event.NextInt(7, 11);
            }

            // Create reservation locking current player rate (INV-08, FR-040).
            var reservation = new Reservation(
                context.NextReservationId(),
                guest.Id,
                selectedType.Id,
                assignedUnit.Id,
                checkInDate,
                checkOutDate,
                partySize,
                selectedType.PlayerNightlyRate,
                context.CurrentGameMinute,
                folio: null,
                channel: channel,
                isCritic: isCritic);
            world.AddReservation(reservation);
            context.Emit(new ReservationCreatedEvent(context.CurrentGameMinute, reservation.Id, assignedUnit.Id, segment));

            // Schedule arrival within [CheckInTime, 22:00) and NoShow check at 23:30.
            int checkInWindowStart = world.Hotel.CheckInTime.MinuteOfDay;
            int checkInWindowEnd = 22 * 60;
            if (checkInWindowStart >= checkInWindowEnd)
            {
                checkInWindowStart = 15 * 60;
            }

            long arrivalMinute;
            if (checkInDate == context.CurrentDay && context.CurrentTime.MinuteOfDay >= checkInWindowStart)
            {
                int minStart = Math.Min(checkInWindowEnd - 1, context.CurrentTime.MinuteOfDay + 1);
                int arrMin = minStart < checkInWindowEnd
                    ? context.Random.Guest.NextInt(minStart, checkInWindowEnd)
                    : checkInWindowEnd;
                arrivalMinute = checkInDate.ToMidnightGameMinute() + arrMin;
            }
            else
            {
                int arrMin = context.Random.Guest.NextInt(checkInWindowStart, checkInWindowEnd);
                arrivalMinute = checkInDate.ToMidnightGameMinute() + arrMin;
            }

            context.Schedule(
                arrivalMinute,
                ScheduledEventTypes.CheckInArrival,
                referenceId: reservation.Id.Value,
                intPayload: 0,
                stringPayload: SimulationContext.FormatLong(arrivalMinute));

            context.Schedule(
                checkInDate.ToMidnightGameMinute() + 1410, // 23:30
                ScheduledEventTypes.ReservationNoShowCheck,
                referenceId: reservation.Id.Value);
        }

        private static void RecordTurnedAway(SimulationContext context, GuestSegment segment, string reason)
        {
            context.World.Hotel.RecordTurnedAway();
            context.Emit(new DemandTurnedAwayEvent(context.CurrentGameMinute, segment, reason));
        }

        private static GuestSegment PickSegment(List<GuestSegmentConfig> segments, double roll)
        {
            double totalWeight = 0.0;
            for (int i = 0; i < segments.Count; i++)
            {
                if (segments[i].ShareWeight > 0f) totalWeight += segments[i].ShareWeight;
            }

            if (totalWeight <= 0.0)
            {
                return GuestSegment.Tourist;
            }

            double target = roll * totalWeight;
            double cumulative = 0.0;
            for (int i = 0; i < segments.Count; i++)
            {
                if (segments[i].ShareWeight <= 0f) continue;
                cumulative += segments[i].ShareWeight;
                if (target <= cumulative)
                {
                    return segments[i].Segment;
                }
            }

            return segments[segments.Count - 1].Segment;
        }

        private static GuestSegmentConfig FindSegmentConfig(List<GuestSegmentConfig> segments, GuestSegment segment)
        {
            for (int i = 0; i < segments.Count; i++)
            {
                if (segments[i].Segment == segment) return segments[i];
            }

            return segments[0];
        }

        private static RoomType? SelectRoomTypeForInquiry(
            State.SimulationWorld world,
            GuestSegmentConfig segCfg,
            int partySize)
        {
            // First try preferred archetypes that have at least one bookable unit matching party size.
            if (segCfg.PreferredArchetypes != null)
            {
                for (int p = 0; p < segCfg.PreferredArchetypes.Count; p++)
                {
                    RoomArchetype arch = segCfg.PreferredArchetypes[p];
                    for (int i = 0; i < world.SortedRoomTypes.Count; i++)
                    {
                        RoomType rt = world.SortedRoomTypes[i];
                        if (rt.Archetype == arch && rt.MaxOccupancy >= partySize && HasBookableUnitOfType(world, rt.Id, partySize))
                        {
                            return rt;
                        }
                    }
                }
            }

            // Fallback: any room type with a bookable unit matching party size.
            for (int i = 0; i < world.SortedRoomTypes.Count; i++)
            {
                RoomType rt = world.SortedRoomTypes[i];
                if (rt.MaxOccupancy >= partySize && HasBookableUnitOfType(world, rt.Id, partySize))
                {
                    return rt;
                }
            }

            return null;
        }

        private static bool HasBookableUnitOfType(State.SimulationWorld world, RoomTypeId roomTypeId, int partySize)
        {
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (u.RoomTypeId == roomTypeId && u.IsBookable && u.MaxOccupancy >= partySize)
                {
                    return true;
                }
            }

            return false;
        }

        private static Unit? FindAvailableUnit(
            State.SimulationWorld world,
            RoomType roomType,
            int partySize,
            GameDate checkInDate,
            GameDate checkOutDate)
        {
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (u.RoomTypeId != roomType.Id || !u.IsBookable || u.MaxOccupancy < partySize)
                {
                    continue;
                }

                if (!world.HasActiveUnitConflict(u.Id, checkInDate, checkOutDate))
                {
                    return u;
                }
            }

            return null;
        }

        private static Unit? FindAnyAvailableUnit(
            State.SimulationWorld world,
            int partySize,
            GameDate checkInDate,
            GameDate checkOutDate)
        {
            for (int i = 0; i < world.SortedUnits.Count; i++)
            {
                Unit u = world.SortedUnits[i];
                if (!u.IsBookable || u.MaxOccupancy < partySize)
                {
                    continue;
                }

                if (!world.HasActiveUnitConflict(u.Id, checkInDate, checkOutDate))
                {
                    return u;
                }
            }

            return null;
        }

        private static float ComputeEventDemandMultiplier(List<MarketEvent> events, GameDate day)
        {
            float mult = 1.0f;
            for (int i = 0; i < events.Count; i++)
            {
                MarketEvent ev = events[i];
                if (day >= ev.StartDate && day <= ev.EndDate)
                {
                    mult *= ev.DemandMultiplier;
                }
            }

            return mult;
        }

        public static float GetOtaDemandMultiplier(float otaSharePercent)
        {
            float clamped = otaSharePercent < 0f ? 0f : (otaSharePercent > 100f ? 100f : otaSharePercent);
            return 0.80f + ((clamped / 100f) * 0.40f);
        }

        public static decimal GetChannelCommissionRate(BookingChannel channel)
            => channel == BookingChannel.Ota ? 0.18m : 0.06m;

        private static string GenerateGuestName(SimulationContext context)
        {
            string first = FirstNames[context.Random.Guest.NextInt(0, FirstNames.Length)];
            string last = LastNames[context.Random.Guest.NextInt(0, LastNames.Length)];
            return string.Concat(first, " ", last);
        }
    }
}
