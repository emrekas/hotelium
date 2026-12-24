using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Common;

namespace Hotelium.Infrastructure.Apaleo
{
    /// <summary>
    /// Deterministic offline <see cref="IHotelDataProvider"/> seeding DEMO-MUC (EUR) and DEMO-BRS (GBP).
    /// Requires zero network access and zero credentials (FR-004).
    /// </summary>
    public sealed class LocalDemoHotelDataProvider : IHotelDataProvider
    {
        public const string DemoMunichId = "DEMO-MUC";
        public const string DemoBristolId = "DEMO-BRS";

        private static readonly DateTimeOffset DefaultImportedAtUtc =
            new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        private readonly Func<DateTimeOffset> _utcNow;

        public string ProviderName => "LocalDemo";

        public LocalDemoHotelDataProvider()
            : this(() => DefaultImportedAtUtc)
        {
        }

        public LocalDemoHotelDataProvider(Func<DateTimeOffset> utcNow)
        {
            _utcNow = utcNow ?? throw new ArgumentNullException(nameof(utcNow));
        }

        public Task<ProviderResult<ProviderConnectionStatus>> TestConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(ProviderResult<ProviderConnectionStatus>.Ok(new ProviderConnectionStatus
            {
                IsConnected = true,
                ProviderName = ProviderName,
                AccountCode = "LOCAL-DEMO",
                DefaultLanguage = "en",
                Message = "Local offline demo provider ready."
            }));
        }

        public Task<ProviderResult<IReadOnlyList<PropertySummaryDto>>> BrowsePropertiesAsync(
            PropertyBrowserFilter filter,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            filter = filter ?? new PropertyBrowserFilter();

            var all = new List<PropertySnapshot>
            {
                BuildMunichSnapshot(_utcNow()),
                BuildBristolSnapshot(_utcNow())
            };

            var summaries = new List<PropertySummaryDto>();
            for (int i = 0; i < all.Count; i++)
            {
                PropertySnapshot p = all[i];
                if (!filter.IncludeTestProperties && p.IsTestProperty)
                {
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(filter.CountryCode) &&
                    !string.Equals(p.Location.CountryCode, filter.CountryCode!.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                summaries.Add(new PropertySummaryDto
                {
                    ProviderName = ProviderName,
                    ExternalPropertyId = p.ExternalPropertyId,
                    ExternalCode = p.ExternalCode,
                    Name = p.Name,
                    City = p.Location.City,
                    CountryCode = p.Location.CountryCode,
                    CurrencyCode = p.CurrencyCode,
                    TimeZone = p.TimeZone,
                    IsTestProperty = p.IsTestProperty,
                    IsArchived = false,
                    UnitCountHint = p.Units.Count
                });
            }

            return Task.FromResult(ProviderResult<IReadOnlyList<PropertySummaryDto>>.Ok(summaries));
        }

        public Task<ProviderResult<PropertySnapshot>> GetPropertySnapshotAsync(
            string externalPropertyId,
            PropertyImportOptions options,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(externalPropertyId))
            {
                return Task.FromResult(ProviderResult<PropertySnapshot>.Fail(
                    ProviderErrorKind.NotFound,
                    "Demo property id cannot be empty."));
            }

            string normalized = externalPropertyId.Trim();
            if (string.Equals(normalized, DemoMunichId, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(ProviderResult<PropertySnapshot>.Ok(BuildMunichSnapshot(_utcNow())));
            }

            if (string.Equals(normalized, DemoBristolId, StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(ProviderResult<PropertySnapshot>.Ok(BuildBristolSnapshot(_utcNow())));
            }

            return Task.FromResult(ProviderResult<PropertySnapshot>.Fail(
                ProviderErrorKind.NotFound,
                $"Local demo property '{normalized}' was not found."));
        }

        private PropertySnapshot BuildMunichSnapshot(DateTimeOffset importedAtUtc)
        {
            return new PropertySnapshot
            {
                SnapshotSchemaVersion = PropertySnapshot.CurrentSnapshotSchemaVersion,
                ProviderName = ProviderName,
                ExternalPropertyId = DemoMunichId,
                ExternalCode = DemoMunichId,
                ImportedAtUtc = importedAtUtc,
                Name = "Hotel Isarblick Munich",
                Description = "Compact riverside boutique hotel near Munich Old Town.",
                IsTestProperty = true,
                Location = new AddressSnapshot
                {
                    Line1 = "Isartorplatz 12",
                    PostalCode = "80331",
                    City = "Munich",
                    RegionCode = "BY",
                    CountryCode = "DE"
                },
                TimeZone = "Europe/Berlin",
                CurrencyCode = "EUR",
                CheckInMinuteOfDay = 900,   // 15:00
                CheckOutMinuteOfDay = 660,  // 11:00
                RoomTypes = new List<RoomTypeSnapshot>
                {
                    new RoomTypeSnapshot
                    {
                        ExternalId = "MUC-SGL",
                        Code = "SGL",
                        Name = "Standard Single",
                        Description = "Quiet single room overlooking the inner courtyard.",
                        MaxPersons = 1,
                        Rank = 1,
                        MemberCount = 3,
                        SuggestedArchetype = RoomArchetype.StandardSingle,
                        BasePriceAmount = 89.00m,
                        BasePriceSourceNote = "LocalDemo baseline EUR rate",
                        AttributeTags = new List<string> { "Quiet Courtyard", "Wi-Fi" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "MUC-DBL",
                        Code = "DBL",
                        Name = "Standard Double",
                        Description = "Bright double room with queen bed.",
                        MaxPersons = 2,
                        Rank = 2,
                        MemberCount = 4,
                        SuggestedArchetype = RoomArchetype.StandardDouble,
                        BasePriceAmount = 129.00m,
                        BasePriceSourceNote = "LocalDemo baseline EUR rate",
                        AttributeTags = new List<string> { "Queen Bed", "Wi-Fi" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "MUC-FAM",
                        Code = "FAM",
                        Name = "Family Room",
                        Description = "Spacious room with queen bed and sofa bed.",
                        MaxPersons = 4,
                        Rank = 3,
                        MemberCount = 3,
                        SuggestedArchetype = RoomArchetype.Family,
                        BasePriceAmount = 179.00m,
                        BasePriceSourceNote = "LocalDemo baseline EUR rate",
                        AttributeTags = new List<string> { "Kitchenette", "Sofa Bed" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "MUC-DLX",
                        Code = "DLX",
                        Name = "Deluxe River Room",
                        Description = "Upper-floor double room with balcony facing the Isar.",
                        MaxPersons = 2,
                        Rank = 4,
                        MemberCount = 2,
                        SuggestedArchetype = RoomArchetype.Deluxe,
                        BasePriceAmount = 219.00m,
                        BasePriceSourceNote = "LocalDemo baseline EUR rate",
                        AttributeTags = new List<string> { "Balcony", "River View" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "MUC-STE",
                        Code = "STE",
                        Name = "Isar Panorama Suite",
                        Description = "Top-floor suite with separate living area and panoramic balcony.",
                        MaxPersons = 4,
                        Rank = 5,
                        MemberCount = 2,
                        SuggestedArchetype = RoomArchetype.Suite,
                        BasePriceAmount = 329.00m,
                        BasePriceSourceNote = "LocalDemo baseline EUR rate",
                        AttributeTags = new List<string> { "Balcony", "Living Area", "Panoramic View" }
                    }
                },
                Units = new List<UnitSnapshot>
                {
                    Unit("MUC-101", "101", "MUC-SGL", 1, 1, UnitCondition.Clean, "Quiet Courtyard", "Wi-Fi"),
                    Unit("MUC-102", "102", "MUC-SGL", 1, 1, UnitCondition.Clean, "Quiet Courtyard", "Wi-Fi"),
                    Unit("MUC-103", "103", "MUC-SGL", 1, 1, UnitCondition.CleanToBeInspected, "Quiet Courtyard", "Wi-Fi"),
                    Unit("MUC-104", "104", "MUC-DBL", 2, 1, UnitCondition.Clean, "Queen Bed", "Wi-Fi"),
                    Unit("MUC-105", "105", "MUC-DBL", 2, 1, UnitCondition.Clean, "Queen Bed", "Wi-Fi"),
                    Unit("MUC-201", "201", "MUC-DBL", 2, 2, UnitCondition.Clean, "Queen Bed", "Wi-Fi"),
                    Unit("MUC-202", "202", "MUC-DBL", 2, 2, UnitCondition.Clean, "Queen Bed", "Wi-Fi"),
                    Unit("MUC-203", "203", "MUC-FAM", 4, 2, UnitCondition.Clean, "Kitchenette", "Sofa Bed"),
                    Unit("MUC-204", "204", "MUC-FAM", 4, 2, UnitCondition.Clean, "Kitchenette", "Sofa Bed"),
                    Unit("MUC-205", "205", "MUC-FAM", 4, 2, UnitCondition.Dirty, "Kitchenette", "Sofa Bed"),
                    Unit("MUC-301", "301", "MUC-DLX", 2, 3, UnitCondition.Clean, "Balcony", "River View"),
                    Unit("MUC-302", "302", "MUC-DLX", 2, 3, UnitCondition.Clean, "Balcony", "River View"),
                    Unit("MUC-401", "401", "MUC-STE", 4, 4, UnitCondition.Clean, "Balcony", "Living Area", "Panoramic View"),
                    Unit("MUC-402", "402", "MUC-STE", 4, 4, UnitCondition.Clean, "Balcony", "Living Area", "Panoramic View")
                },
                Warnings = new List<string>()
            };
        }

        private PropertySnapshot BuildBristolSnapshot(DateTimeOffset importedAtUtc)
        {
            return new PropertySnapshot
            {
                SnapshotSchemaVersion = PropertySnapshot.CurrentSnapshotSchemaVersion,
                ProviderName = ProviderName,
                ExternalPropertyId = DemoBristolId,
                ExternalCode = DemoBristolId,
                ImportedAtUtc = importedAtUtc,
                Name = "Harborview Inn Bristol",
                Description = "Waterfront inn overlooking Bristol Harbourside.",
                IsTestProperty = true,
                Location = new AddressSnapshot
                {
                    Line1 = "48 Harbourside Walk",
                    PostalCode = "BS1 5UH",
                    City = "Bristol",
                    CountryCode = "GB"
                },
                TimeZone = "Europe/London",
                CurrencyCode = "GBP",
                CheckInMinuteOfDay = 900,   // 15:00
                CheckOutMinuteOfDay = 660,  // 11:00
                RoomTypes = new List<RoomTypeSnapshot>
                {
                    new RoomTypeSnapshot
                    {
                        ExternalId = "BRS-SGL",
                        Code = "SGL",
                        Name = "Harbour Single",
                        Description = "Cozy single room with desk and fast Wi-Fi.",
                        MaxPersons = 1,
                        Rank = 1,
                        MemberCount = 2,
                        SuggestedArchetype = RoomArchetype.StandardSingle,
                        BasePriceAmount = 75.00m,
                        BasePriceSourceNote = "LocalDemo baseline GBP rate",
                        AttributeTags = new List<string> { "Work Desk", "Wi-Fi" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "BRS-DBL",
                        Code = "DBL",
                        Name = "Harbour Double",
                        Description = "Classic double room with harbour breeze.",
                        MaxPersons = 2,
                        Rank = 2,
                        MemberCount = 4,
                        SuggestedArchetype = RoomArchetype.StandardDouble,
                        BasePriceAmount = 115.00m,
                        BasePriceSourceNote = "LocalDemo baseline GBP rate",
                        AttributeTags = new List<string> { "King Bed", "Wi-Fi" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "BRS-FAM",
                        Code = "FAM",
                        Name = "Family Wharf Room",
                        Description = "Larger room suited for coastal family stays.",
                        MaxPersons = 4,
                        Rank = 3,
                        MemberCount = 2,
                        SuggestedArchetype = RoomArchetype.Family,
                        BasePriceAmount = 159.00m,
                        BasePriceSourceNote = "LocalDemo baseline GBP rate",
                        AttributeTags = new List<string> { "Sofa Bed", "Tea Station" }
                    },
                    new RoomTypeSnapshot
                    {
                        ExternalId = "BRS-DLX",
                        Code = "DLX",
                        Name = "Deluxe Marina View",
                        Description = "Corner room with wide marina windows.",
                        MaxPersons = 2,
                        Rank = 4,
                        MemberCount = 2,
                        SuggestedArchetype = RoomArchetype.Deluxe,
                        BasePriceAmount = 199.00m,
                        BasePriceSourceNote = "LocalDemo baseline GBP rate",
                        AttributeTags = new List<string> { "Marina View", "Seating Area" }
                    }
                },
                Units = new List<UnitSnapshot>
                {
                    Unit("BRS-101", "101", "BRS-SGL", 1, 1, UnitCondition.Clean, "Work Desk", "Wi-Fi"),
                    Unit("BRS-102", "102", "BRS-SGL", 1, 1, UnitCondition.Clean, "Work Desk", "Wi-Fi"),
                    Unit("BRS-103", "103", "BRS-DBL", 2, 1, UnitCondition.Clean, "King Bed", "Wi-Fi"),
                    Unit("BRS-104", "104", "BRS-DBL", 2, 1, UnitCondition.Clean, "King Bed", "Wi-Fi"),
                    Unit("BRS-201", "201", "BRS-DBL", 2, 2, UnitCondition.Clean, "King Bed", "Wi-Fi"),
                    Unit("BRS-202", "202", "BRS-DBL", 2, 2, UnitCondition.Clean, "King Bed", "Wi-Fi"),
                    Unit("BRS-203", "203", "BRS-FAM", 4, 2, UnitCondition.Clean, "Sofa Bed", "Tea Station"),
                    Unit("BRS-204", "204", "BRS-FAM", 4, 2, UnitCondition.Clean, "Sofa Bed", "Tea Station"),
                    Unit("BRS-301", "301", "BRS-DLX", 2, 3, UnitCondition.Clean, "Marina View", "Seating Area"),
                    Unit("BRS-302", "302", "BRS-DLX", 2, 3, UnitCondition.Clean, "Marina View", "Seating Area")
                },
                Warnings = new List<string>()
            };
        }

        private static UnitSnapshot Unit(
            string externalId,
            string unitNumber,
            string roomTypeId,
            int maxPersons,
            int floorHint,
            UnitCondition condition,
            params string[] tags)
        {
            return new UnitSnapshot
            {
                ExternalId = externalId,
                UnitNumber = unitNumber,
                ExternalRoomTypeId = roomTypeId,
                MaxPersons = maxPersons,
                FloorHint = floorHint,
                InitialCondition = condition,
                InitialMaintenance = MaintenanceState.None,
                AttributeTags = new List<string>(tags)
            };
        }
    }
}
