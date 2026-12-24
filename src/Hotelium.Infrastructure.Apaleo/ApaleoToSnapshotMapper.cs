using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Common;

namespace Hotelium.Infrastructure.Apaleo
{
    /// <summary>
    /// Maps internal read-only Apaleo DTOs (Contract A) into provider-agnostic <see cref="PropertySnapshot"/> (Contract B).
    /// </summary>
    internal static class ApaleoToSnapshotMapper
    {
        public const string ProviderName = "Apaleo";
        public const int DefaultCheckInMinuteOfDay = 900;  // 15:00
        public const int DefaultCheckOutMinuteOfDay = 660; // 11:00

        private static readonly Regex TrailingRoomDigitsRegex =
            new Regex(@"(?:^|[^A-Za-z0-9])(?:Room\s*|Rm\s*)?(\d{3,4})(?:[A-Za-z])?$",
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex ExplicitFloorPrefixRegex =
            new Regex(@"^(?:F|FL|FLOOR|L|LVL)\s*(\d{1,2})[\s\-_/]",
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static PropertySummaryDto MapSummary(ApaleoPropertyItemDto item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            return new PropertySummaryDto
            {
                ProviderName = ProviderName,
                ExternalPropertyId = item.Id ?? string.Empty,
                ExternalCode = item.Code ?? string.Empty,
                Name = item.Name ?? string.Empty,
                City = item.Location?.City ?? string.Empty,
                CountryCode = NormalizeCountryCode(item.Location?.CountryCode),
                CurrencyCode = NormalizeCurrencyCode(item.CurrencyCode),
                TimeZone = string.IsNullOrWhiteSpace(item.TimeZone) ? "UTC" : item.TimeZone!.Trim(),
                IsTestProperty = string.Equals(item.Status, "Test", StringComparison.OrdinalIgnoreCase),
                IsArchived = item.IsArchived,
                UnitCountHint = null
            };
        }

        public static PropertySnapshot MapSnapshot(
            ApaleoPropertyDetailDto property,
            IReadOnlyList<ApaleoUnitGroupItemDto> unitGroups,
            IReadOnlyList<ApaleoUnitItemDto> units,
            IReadOnlyList<ApaleoRatePlanItemDto> ratePlans,
            IReadOnlyDictionary<string, IReadOnlyList<ApaleoRateItemDto>> ratesByRatePlanId,
            IReadOnlyList<ApaleoTimeSliceDefinitionDto>? timeSliceDefinitions,
            IReadOnlyList<ApaleoUnitAttributeDto>? attributeCatalog,
            IReadOnlyList<ApaleoServiceItemDto>? services,
            IReadOnlyList<ApaleoMaintenanceItemDto>? maintenances,
            string? preferredLanguage,
            string? accountDefaultLanguage,
            DateTimeOffset importedAtUtc,
            IEnumerable<string>? initialWarnings = null)
        {
            if (property == null) throw new ArgumentNullException(nameof(property));

            var warnings = new List<string>();
            if (initialWarnings != null)
            {
                warnings.AddRange(initialWarnings);
            }

            (int checkInMinute, int checkOutMinute) = ResolveCheckInOutMinutes(timeSliceDefinitions, ratePlans);

            var snapshot = new PropertySnapshot
            {
                SnapshotSchemaVersion = PropertySnapshot.CurrentSnapshotSchemaVersion,
                ProviderName = ProviderName,
                ExternalPropertyId = property.Id ?? string.Empty,
                ExternalCode = property.Code ?? string.Empty,
                ImportedAtUtc = importedAtUtc,
                Name = ResolveLocalized(property.Name, preferredLanguage, accountDefaultLanguage),
                Description = ResolveLocalized(property.Description, preferredLanguage, accountDefaultLanguage),
                IsTestProperty = string.Equals(property.Status, "Test", StringComparison.OrdinalIgnoreCase),
                Location = MapAddress(property.Location),
                TimeZone = string.IsNullOrWhiteSpace(property.TimeZone) ? "UTC" : property.TimeZone!.Trim(),
                CurrencyCode = NormalizeCurrencyCode(property.CurrencyCode),
                CheckInMinuteOfDay = checkInMinute,
                CheckOutMinuteOfDay = checkOutMinute,
                Warnings = warnings
            };

            // Index optional attribute catalog for ID-based name enrichment
            var catalogNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (attributeCatalog != null)
            {
                for (int i = 0; i < attributeCatalog.Count; i++)
                {
                    ApaleoUnitAttributeDto attr = attributeCatalog[i];
                    if (!string.IsNullOrWhiteSpace(attr.Id) && !string.IsNullOrWhiteSpace(attr.Name))
                    {
                        catalogNames[attr.Id!] = attr.Name!.Trim();
                    }
                }
            }

            // Index active scheduled maintenances overlapping importedAtUtc
            var activeMaintenances = BuildActiveMaintenanceLookup(maintenances, importedAtUtc);

            // Filter unit groups to BedRoom only
            var bedRoomGroups = new List<ApaleoUnitGroupItemDto>();
            var bedRoomGroupIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int skippedNonBedRoomGroups = 0;
            for (int i = 0; i < unitGroups.Count; i++)
            {
                ApaleoUnitGroupItemDto group = unitGroups[i];
                if (string.IsNullOrWhiteSpace(group.Id))
                {
                    continue;
                }

                if (string.Equals(group.Type, "BedRoom", StringComparison.OrdinalIgnoreCase))
                {
                    bedRoomGroups.Add(group);
                    bedRoomGroupIds.Add(group.Id!);
                }
                else
                {
                    skippedNonBedRoomGroups++;
                }
            }

            if (skippedNonBedRoomGroups > 0)
            {
                warnings.Add($"Skipped {skippedNonBedRoomGroups} non-BedRoom unit group(s).");
            }

            // Map active units belonging to BedRoom unit groups
            var attributesByGroup = new Dictionary<string, SortedSet<string>>(StringComparer.OrdinalIgnoreCase);
            var maxPersonsByGroup = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            int unassignedSkipped = 0;
            int nonBedRoomUnitsSkipped = 0;
            int archivedUnitsSkipped = 0;

            for (int i = 0; i < units.Count; i++)
            {
                ApaleoUnitItemDto unit = units[i];
                if (unit.IsArchived)
                {
                    archivedUnitsSkipped++;
                    continue;
                }

                string? groupId = unit.UnitGroup?.Id;
                if (string.IsNullOrWhiteSpace(groupId))
                {
                    unassignedSkipped++;
                    continue;
                }

                if (!bedRoomGroupIds.Contains(groupId!))
                {
                    nonBedRoomUnitsSkipped++;
                    continue;
                }

                var unitTags = ExtractUnitAttributeTags(unit.Attributes, catalogNames);
                if (!attributesByGroup.TryGetValue(groupId!, out SortedSet<string>? groupTags))
                {
                    groupTags = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
                    attributesByGroup[groupId!] = groupTags;
                }

                for (int t = 0; t < unitTags.Count; t++)
                {
                    groupTags.Add(unitTags[t]);
                }

                if (!maxPersonsByGroup.TryGetValue(groupId!, out int currentMax) || unit.MaxPersons > currentMax)
                {
                    maxPersonsByGroup[groupId!] = unit.MaxPersons;
                }

                MaintenanceState maintenanceState = MapMaintenance(unit.Status?.Maintenance?.Type);
                if (maintenanceState == MaintenanceState.None &&
                    !string.IsNullOrWhiteSpace(unit.Id) &&
                    activeMaintenances.TryGetValue(unit.Id!, out MaintenanceState scheduled))
                {
                    maintenanceState = scheduled;
                }

                snapshot.Units.Add(new UnitSnapshot
                {
                    ExternalId = unit.Id ?? string.Empty,
                    UnitNumber = unit.Name ?? string.Empty,
                    ExternalRoomTypeId = groupId,
                    MaxPersons = unit.MaxPersons > 0 ? unit.MaxPersons : 1,
                    AttributeTags = unitTags,
                    InitialCondition = MapCondition(unit.Status?.Condition),
                    InitialMaintenance = maintenanceState,
                    FloorHint = InferFloorHint(unit.Name)
                });
            }

            if (archivedUnitsSkipped > 0)
            {
                warnings.Add($"Skipped {archivedUnitsSkipped} archived unit(s).");
            }

            if (unassignedSkipped > 0)
            {
                warnings.Add($"{unassignedSkipped} unassigned unit(s) skipped.");
            }

            if (nonBedRoomUnitsSkipped > 0)
            {
                warnings.Add($"{nonBedRoomUnitsSkipped} unit(s) in non-BedRoom unit group(s) skipped.");
            }

            // Precompute median rates for every fetched rate plan ID
            var medianByRatePlanId = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, IReadOnlyList<ApaleoRateItemDto>> entry in ratesByRatePlanId)
            {
                medianByRatePlanId[entry.Key] = ComputeMedianRate(entry.Value);
            }

            // Map unit groups -> RoomTypeSnapshot
            for (int i = 0; i < bedRoomGroups.Count; i++)
            {
                ApaleoUnitGroupItemDto group = bedRoomGroups[i];
                string groupId = group.Id!;

                int maxPersons = group.MaxPersons.HasValue && group.MaxPersons.Value > 0
                    ? group.MaxPersons.Value
                    : (maxPersonsByGroup.TryGetValue(groupId, out int unitMax) && unitMax > 0 ? unitMax : 2);

                var tags = attributesByGroup.TryGetValue(groupId, out SortedSet<string>? groupTags)
                    ? new List<string>(groupTags)
                    : new List<string>();

                (decimal? basePrice, string sourceNote, string? warning) = ResolveBasePriceForGroup(
                    group,
                    ratePlans,
                    medianByRatePlanId);

                if (warning != null)
                {
                    warnings.Add(warning);
                }

                snapshot.RoomTypes.Add(new RoomTypeSnapshot
                {
                    ExternalId = groupId,
                    Code = group.Code ?? string.Empty,
                    Name = group.Name ?? string.Empty,
                    Description = group.Description ?? string.Empty,
                    MaxPersons = maxPersons,
                    Rank = group.Rank,
                    MemberCount = group.MemberCount,
                    SuggestedArchetype = ClassifyArchetype(group.Name, group.Code, maxPersons),
                    BasePriceAmount = basePrice,
                    BasePriceSourceNote = sourceNote,
                    AttributeTags = tags
                });
            }

            if (services != null && services.Count > 0)
            {
                warnings.Add($"Observed {services.Count} optional property service(s) (not persisted in snapshot schema v1).");
            }

            return snapshot;
        }

        public static string ResolveLocalized(
            IReadOnlyDictionary<string, string>? map,
            string? preferredLanguage,
            string? defaultLanguage)
        {
            if (map == null || map.Count == 0)
            {
                return string.Empty;
            }

            string? resolved =
                TryGetLanguageValue(map, preferredLanguage) ??
                TryGetLanguageValue(map, defaultLanguage) ??
                TryGetLanguageValue(map, "en");
            if (resolved != null)
            {
                return resolved;
            }

            var sortedKeys = new List<string>(map.Keys);
            sortedKeys.Sort(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < sortedKeys.Count; i++)
            {
                string val = map[sortedKeys[i]];
                if (!string.IsNullOrWhiteSpace(val))
                {
                    return val.Trim();
                }
            }

            return string.Empty;
        }

        public static RoomArchetype ClassifyArchetype(string? name, string? code, int maxPersons)
        {
            string haystack = $"{name ?? string.Empty} {code ?? string.Empty}".ToLowerInvariant();

            if (haystack.Contains("suite") || haystack.Contains("penthouse") || haystack.Contains("loft"))
            {
                return RoomArchetype.Suite;
            }

            if (haystack.Contains("deluxe") || haystack.Contains("superior") ||
                haystack.Contains("executive") || haystack.Contains("premium") || haystack.Contains("junior"))
            {
                return RoomArchetype.Deluxe;
            }

            if (haystack.Contains("family") || haystack.Contains("quad") ||
                haystack.Contains("triple") || haystack.Contains("apartment") || haystack.Contains("fam"))
            {
                return RoomArchetype.Family;
            }

            if (haystack.Contains("single") || haystack.Contains("solo") || haystack.Contains("sgl"))
            {
                return RoomArchetype.StandardSingle;
            }

            if (haystack.Contains("double") || haystack.Contains("queen") ||
                haystack.Contains("king") || haystack.Contains("twin") || haystack.Contains("dbl"))
            {
                return RoomArchetype.StandardDouble;
            }

            if (maxPersons <= 1) return RoomArchetype.StandardSingle;
            if (maxPersons == 2) return RoomArchetype.StandardDouble;
            if (maxPersons <= 4) return RoomArchetype.Family;
            return RoomArchetype.Suite;
        }

        public static int? InferFloorHint(string? unitName)
        {
            if (string.IsNullOrWhiteSpace(unitName))
            {
                return null;
            }

            string trimmed = unitName!.Trim();

            Match explicitFloor = ExplicitFloorPrefixRegex.Match(trimmed);
            if (explicitFloor.Success &&
                int.TryParse(explicitFloor.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int floorPrefix))
            {
                return floorPrefix;
            }

            Match roomDigits = TrailingRoomDigitsRegex.Match(trimmed);
            if (roomDigits.Success &&
                int.TryParse(roomDigits.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int roomNumber))
            {
                int floor = roomNumber / 100;
                if (floor >= 0 && floor <= 99)
                {
                    return floor;
                }
            }

            return null;
        }

        public static ApaleoRatePlanItemDto? SelectRepresentativeRatePlan(
            string unitGroupId,
            IReadOnlyList<ApaleoRatePlanItemDto> ratePlans)
        {
            var candidates = new List<ApaleoRatePlanItemDto>();
            for (int i = 0; i < ratePlans.Count; i++)
            {
                ApaleoRatePlanItemDto rp = ratePlans[i];
                if (string.IsNullOrWhiteSpace(rp.Id) || rp.IsArchived == true)
                {
                    continue;
                }

                if (!string.Equals(rp.UnitGroup?.Id, unitGroupId, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (rp.TimeSliceDefinition != null &&
                    !string.IsNullOrWhiteSpace(rp.TimeSliceDefinition.Template) &&
                    !string.Equals(rp.TimeSliceDefinition.Template, "OverNight", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                bool isPublic = rp.PromoCodes == null || rp.PromoCodes.Count == 0;
                if (!isPublic)
                {
                    continue;
                }

                candidates.Add(rp);
            }

            if (candidates.Count == 0)
            {
                return null;
            }

            candidates.Sort((a, b) =>
            {
                // Prefer non-derived, then bookable, then lowest derivationLevel, then deterministic code/id
                int derivedCmp = a.IsDerived.CompareTo(b.IsDerived);
                if (derivedCmp != 0) return derivedCmp;

                int bookableCmp = b.IsBookable.CompareTo(a.IsBookable);
                if (bookableCmp != 0) return bookableCmp;

                int levelCmp = a.DerivationLevel.CompareTo(b.DerivationLevel);
                if (levelCmp != 0) return levelCmp;

                int codeCmp = StringComparer.OrdinalIgnoreCase.Compare(a.Code ?? string.Empty, b.Code ?? string.Empty);
                if (codeCmp != 0) return codeCmp;

                return StringComparer.OrdinalIgnoreCase.Compare(a.Id ?? string.Empty, b.Id ?? string.Empty);
            });

            return candidates[0];
        }

        public static decimal? ComputeMedianRate(IReadOnlyList<ApaleoRateItemDto>? rates)
        {
            if (rates == null || rates.Count == 0)
            {
                return null;
            }

            var initialized = new List<decimal>();
            for (int i = 0; i < rates.Count; i++)
            {
                decimal? amount = rates[i].Price?.Amount;
                if (amount.HasValue && amount.Value >= 0m)
                {
                    initialized.Add(amount.Value);
                }
            }

            if (initialized.Count == 0)
            {
                return null;
            }

            initialized.Sort();
            int mid = initialized.Count / 2;
            if ((initialized.Count % 2) == 1)
            {
                return decimal.Round(initialized[mid], 2, MidpointRounding.AwayFromZero);
            }

            decimal avg = (initialized[mid - 1] + initialized[mid]) / 2m;
            return decimal.Round(avg, 2, MidpointRounding.AwayFromZero);
        }

        private static (decimal? Price, string SourceNote, string? Warning) ResolveBasePriceForGroup(
            ApaleoUnitGroupItemDto group,
            IReadOnlyList<ApaleoRatePlanItemDto> ratePlans,
            IReadOnlyDictionary<string, decimal?> medianByRatePlanId)
        {
            ApaleoRatePlanItemDto? selected = SelectRepresentativeRatePlan(group.Id!, ratePlans);
            if (selected == null || string.IsNullOrWhiteSpace(selected.Id))
            {
                string label = string.IsNullOrWhiteSpace(group.Code) ? (group.Name ?? group.Id!) : group.Code!;
                return (
                    null,
                    "No public OverNight rate plan found; archetype fallback required",
                    $"Room type '{label}' has no public OverNight rate plan; BasePriceAmount left null for fallback.");
            }

            string planLabel = string.IsNullOrWhiteSpace(selected.Code) ? selected.Id! : selected.Code!;
            if (medianByRatePlanId.TryGetValue(selected.Id!, out decimal? directMedian) && directMedian.HasValue)
            {
                return (directMedian.Value, $"Median initialized rate from plan '{planLabel}'", null);
            }

            if (selected.IsDerived &&
                selected.PricingRule?.BaseRatePlan?.Id != null &&
                selected.PricingRule.Value.HasValue &&
                medianByRatePlanId.TryGetValue(selected.PricingRule.BaseRatePlan.Id, out decimal? baseMedian) &&
                baseMedian.HasValue)
            {
                decimal? derived = ApplyPricingRule(baseMedian.Value, selected.PricingRule.Type, selected.PricingRule.Value.Value);
                if (derived.HasValue && derived.Value >= 0m)
                {
                    return (
                        derived.Value,
                        $"Derived from base plan '{selected.PricingRule.BaseRatePlan.Code ?? selected.PricingRule.BaseRatePlan.Id}' via '{planLabel}'",
                        null);
                }
            }

            string groupLabel = string.IsNullOrWhiteSpace(group.Code) ? (group.Name ?? group.Id!) : group.Code!;
            return (
                null,
                $"Rate plan '{planLabel}' missing initialized prices; archetype fallback required",
                $"Rate plan '{planLabel}' for room type '{groupLabel}' has no initialized prices; BasePriceAmount left null for fallback.");
        }

        private static decimal? ApplyPricingRule(decimal baseAmount, string? ruleType, decimal value)
        {
            if (string.Equals(ruleType, "Absolute", StringComparison.OrdinalIgnoreCase))
            {
                return decimal.Round(baseAmount + value, 2, MidpointRounding.AwayFromZero);
            }

            if (string.Equals(ruleType, "Percent", StringComparison.OrdinalIgnoreCase))
            {
                return decimal.Round(baseAmount * (1m + (value / 100m)), 2, MidpointRounding.AwayFromZero);
            }

            return null;
        }

        private static (int CheckInMinute, int CheckOutMinute) ResolveCheckInOutMinutes(
            IReadOnlyList<ApaleoTimeSliceDefinitionDto>? definitions,
            IReadOnlyList<ApaleoRatePlanItemDto> ratePlans)
        {
            ApaleoTimeSliceDefinitionDto? chosen = null;

            if (definitions != null)
            {
                for (int i = 0; i < definitions.Count; i++)
                {
                    ApaleoTimeSliceDefinitionDto def = definitions[i];
                    if (string.Equals(def.Template, "OverNight", StringComparison.OrdinalIgnoreCase))
                    {
                        if (def.IsUsed)
                        {
                            chosen = def;
                            break;
                        }

                        if (chosen == null)
                        {
                            chosen = def;
                        }
                    }
                }
            }

            if (chosen == null)
            {
                for (int i = 0; i < ratePlans.Count; i++)
                {
                    ApaleoTimeSliceDefinitionDto? embedded = ratePlans[i].TimeSliceDefinition;
                    if (embedded != null &&
                        string.Equals(embedded.Template, "OverNight", StringComparison.OrdinalIgnoreCase))
                    {
                        chosen = embedded;
                        break;
                    }
                }
            }

            if (chosen == null)
            {
                return (DefaultCheckInMinuteOfDay, DefaultCheckOutMinuteOfDay);
            }

            int checkIn = TryParseMinuteOfDay(chosen.CheckInTime) ?? DefaultCheckInMinuteOfDay;
            int checkOut = TryParseMinuteOfDay(chosen.CheckOutTime) ?? DefaultCheckOutMinuteOfDay;
            return (checkIn, checkOut);
        }

        private static int? TryParseMinuteOfDay(string? rawTime)
        {
            if (string.IsNullOrWhiteSpace(rawTime))
            {
                return null;
            }

            if (TimeSpan.TryParse(rawTime!.Trim(), CultureInfo.InvariantCulture, out TimeSpan parsed))
            {
                int minutes = (parsed.Hours * 60) + parsed.Minutes;
                if (minutes >= 0 && minutes < 1440)
                {
                    return minutes;
                }
            }

            return null;
        }

        private static string? TryGetLanguageValue(IReadOnlyDictionary<string, string> map, string? languageCode)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
            {
                return null;
            }

            string target = languageCode!.Trim();
            foreach (KeyValuePair<string, string> kvp in map)
            {
                if (string.Equals(kvp.Key, target, StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(kvp.Value))
                {
                    return kvp.Value.Trim();
                }
            }

            return null;
        }

        private static AddressSnapshot MapAddress(ApaleoAddressDto? address)
        {
            if (address == null)
            {
                return new AddressSnapshot();
            }

            return new AddressSnapshot
            {
                Line1 = address.AddressLine1 ?? string.Empty,
                Line2 = address.AddressLine2,
                PostalCode = address.PostalCode ?? string.Empty,
                City = address.City ?? string.Empty,
                RegionCode = address.RegionCode,
                CountryCode = NormalizeCountryCode(address.CountryCode)
            };
        }

        private static List<string> ExtractUnitAttributeTags(
            IReadOnlyList<ApaleoUnitAttributeDto>? attributes,
            IReadOnlyDictionary<string, string> catalogNames)
        {
            if (attributes == null || attributes.Count == 0)
            {
                return new List<string>();
            }

            var seen = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < attributes.Count; i++)
            {
                ApaleoUnitAttributeDto attr = attributes[i];
                string? label = null;
                if (!string.IsNullOrWhiteSpace(attr.Name))
                {
                    label = attr.Name!.Trim();
                }
                else if (!string.IsNullOrWhiteSpace(attr.Id) &&
                         catalogNames.TryGetValue(attr.Id!, out string? catalogName))
                {
                    label = catalogName;
                }

                if (!string.IsNullOrWhiteSpace(label))
                {
                    seen.Add(label!);
                }
            }

            return new List<string>(seen);
        }

        private static Dictionary<string, MaintenanceState> BuildActiveMaintenanceLookup(
            IReadOnlyList<ApaleoMaintenanceItemDto>? maintenances,
            DateTimeOffset asOfUtc)
        {
            var result = new Dictionary<string, MaintenanceState>(StringComparer.OrdinalIgnoreCase);
            if (maintenances == null || maintenances.Count == 0)
            {
                return result;
            }

            for (int i = 0; i < maintenances.Count; i++)
            {
                ApaleoMaintenanceItemDto item = maintenances[i];
                string? unitId = item.Unit?.Id;
                if (string.IsNullOrWhiteSpace(unitId))
                {
                    continue;
                }

                bool startsBefore = !item.From.HasValue || item.From.Value <= asOfUtc;
                bool endsAfter = !item.To.HasValue || item.To.Value > asOfUtc;
                if (!startsBefore || !endsAfter)
                {
                    continue;
                }

                MaintenanceState state = MapMaintenance(item.Type);
                if (state == MaintenanceState.None)
                {
                    continue;
                }

                if (!result.TryGetValue(unitId!, out MaintenanceState existing) ||
                    (int)state > (int)existing)
                {
                    result[unitId!] = state;
                }
            }

            return result;
        }

        private static UnitCondition MapCondition(string? rawCondition)
        {
            if (string.Equals(rawCondition, "Dirty", StringComparison.OrdinalIgnoreCase))
            {
                return UnitCondition.Dirty;
            }

            if (string.Equals(rawCondition, "CleanToBeInspected", StringComparison.OrdinalIgnoreCase))
            {
                return UnitCondition.CleanToBeInspected;
            }

            return UnitCondition.Clean;
        }

        private static MaintenanceState MapMaintenance(string? rawMaintenanceType)
        {
            if (string.Equals(rawMaintenanceType, "OutOfService", StringComparison.OrdinalIgnoreCase))
            {
                return MaintenanceState.OutOfService;
            }

            if (string.Equals(rawMaintenanceType, "OutOfOrder", StringComparison.OrdinalIgnoreCase))
            {
                return MaintenanceState.OutOfOrder;
            }

            if (string.Equals(rawMaintenanceType, "OutOfInventory", StringComparison.OrdinalIgnoreCase))
            {
                return MaintenanceState.OutOfInventory;
            }

            return MaintenanceState.None;
        }

        private static string NormalizeCountryCode(string? raw)
            => string.IsNullOrWhiteSpace(raw) ? string.Empty : raw!.Trim().ToUpperInvariant();

        private static string NormalizeCurrencyCode(string? raw)
            => string.IsNullOrWhiteSpace(raw) ? "EUR" : raw!.Trim().ToUpperInvariant();
    }
}
