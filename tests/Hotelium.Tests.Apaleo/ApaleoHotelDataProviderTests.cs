using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Hotelium.Application.Abstractions;
using Hotelium.Domain.Common;
using Hotelium.Infrastructure.Apaleo;
using Newtonsoft.Json;
using NUnit.Framework;

namespace Hotelium.Tests.Apaleo
{
    [TestFixture]
    public sealed class ApaleoHotelDataProviderTests
    {
        private static readonly DateTimeOffset FixedNow = new DateTimeOffset(2026, 7, 15, 10, 0, 0, TimeSpan.Zero);

        private static ICredentialProvider CreateCredentials()
        {
            var creds = new EnvironmentAndFileCredentialProvider(_ => null, Array.Empty<string>());
            creds.SetSessionCredentials(new ProviderCredentials(
                "client-1",
                "secret-1",
                "https://api.example.test",
                "https://auth.example.test/token",
                "test"));
            return creds;
        }

        private static MockHttpMessageHandler CreateTokenHandler(string token = "valid-token")
            => new MockHttpMessageHandler(_ => MockHttpMessageHandler.Json(
                HttpStatusCode.OK,
                $@"{{""access_token"":""{token}"",""expires_in"":3600}}"));

        [Test]
        public async Task BrowsePropertiesAsync_Handles204EndOfPagination_WithPageSize500()
        {
            var apiHandler = new MockHttpMessageHandler(req =>
            {
                string query = req.RequestUri!.Query;
                if (query.Contains("pageNumber=1"))
                {
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""properties"": [
                            {
                                ""id"": ""PROP-1"",
                                ""code"": ""MUC"",
                                ""name"": ""Munich Test"",
                                ""companyName"": ""SECRET GMBH"",
                                ""taxId"": ""DE999999999"",
                                ""bankAccount"": { ""iban"": ""DE0012345"" },
                                ""location"": { ""addressLine1"": ""Str 1"", ""postalCode"": ""80331"", ""city"": ""Munich"", ""countryCode"": ""DE"" },
                                ""timeZone"": ""Europe/Berlin"",
                                ""currencyCode"": ""EUR"",
                                ""status"": ""Test"",
                                ""isArchived"": false
                            }
                        ],
                        ""count"": 2
                    }");
                }

                if (query.Contains("pageNumber=2"))
                {
                    return MockHttpMessageHandler.NoContent();
                }

                return MockHttpMessageHandler.Status(HttpStatusCode.BadRequest);
            });

            using var provider = new ApaleoHotelDataProvider(
                new ApaleoOptions(),
                CreateCredentials(),
                apiHandler,
                CreateTokenHandler(),
                utcNow: () => FixedNow);

            var result = await provider.BrowsePropertiesAsync(new PropertyBrowserFilter());

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Has.Count.EqualTo(1));
            Assert.That(result.Value![0].ExternalPropertyId, Is.EqualTo("PROP-1"));
            Assert.That(result.Value[0].IsTestProperty, Is.True);
            Assert.That(apiHandler.Requests, Has.Count.EqualTo(2));
            Assert.That(apiHandler.Requests[0].RequestUri!.Query, Does.Contain("pageSize=500"));
            Assert.That(apiHandler.Requests[1].RequestUri!.Query, Does.Contain("pageNumber=2"));
            Assert.That(apiHandler.Requests, Has.All.Matches<RecordedRequest>(r => r.Method == HttpMethod.Get));
        }

        [Test]
        public async Task GetPropertySnapshotAsync_StripsSensitiveFields_NeverCallsReservations_HandlesUninitializedRate()
        {
            var apiHandler = new MockHttpMessageHandler(req =>
            {
                string path = req.RequestUri!.AbsolutePath;
                string query = req.RequestUri.Query;

                Assert.That(path, Does.Not.Contain("reservations"), "Adapter must never fetch reservations/guest PII.");
                Assert.That(path, Does.Not.Contain("finance"), "Adapter must never call finance endpoints.");

                if (path == "/account/v1/accounts/current")
                {
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""code"": ""ACC1"",
                        ""name"": ""Demo Account"",
                        ""defaultLanguage"": ""en"",
                        ""type"": ""Trial""
                    }");
                }

                if (path == "/inventory/v1/properties/MUC1")
                {
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""id"": ""MUC1"",
                        ""code"": ""MUC"",
                        ""name"": { ""en"": ""Alpen Hotel"", ""de"": ""Alpenhof"" },
                        ""description"": { ""en"": ""City hotel"", ""de"": ""Stadthotel"" },
                        ""companyName"": ""SENSITIVE_COMPANY_LLC"",
                        ""managingDirectors"": ""SENSITIVE_DIRECTOR"",
                        ""commercialRegisterEntry"": ""HRB 123456"",
                        ""taxId"": ""DE123456789"",
                        ""bankAccount"": { ""iban"": ""DE89370400440532013000"", ""bic"": ""COBADEFFXXX"", ""bank"": ""SENSITIVE_BANK"" },
                        ""paymentTerms"": { ""en"": ""SENSITIVE_TERMS"" },
                        ""location"": { ""addressLine1"": ""Hauptstr 1"", ""postalCode"": ""80331"", ""city"": ""Munich"", ""countryCode"": ""DE"" },
                        ""timeZone"": ""Europe/Berlin"",
                        ""currencyCode"": ""EUR"",
                        ""status"": ""Live"",
                        ""isArchived"": false
                    }");
                }

                if (path == "/inventory/v1/unit-groups")
                {
                    if (!query.Contains("pageNumber=1")) return MockHttpMessageHandler.NoContent();
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""unitGroups"": [
                            { ""id"": ""UG-DBL"", ""code"": ""DBL"", ""name"": ""Standard Double"", ""description"": ""Double room"", ""memberCount"": 1, ""maxPersons"": 2, ""rank"": 1, ""type"": ""BedRoom"" },
                            { ""id"": ""UG-STE"", ""code"": ""STE"", ""name"": ""Panorama Suite"", ""description"": ""Suite"", ""memberCount"": 1, ""maxPersons"": 4, ""rank"": 3, ""type"": ""BedRoom"" },
                            { ""id"": ""UG-PRK"", ""code"": ""PRK"", ""name"": ""Garage"", ""description"": ""Parking"", ""memberCount"": 1, ""maxPersons"": 1, ""type"": ""ParkingLot"" }
                        ],
                        ""count"": 3
                    }");
                }

                if (path == "/inventory/v1/units")
                {
                    if (!query.Contains("pageNumber=1")) return MockHttpMessageHandler.NoContent();
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""units"": [
                            {
                                ""id"": ""U-1"", ""name"": ""204"", ""description"": ""Room 204"", ""maxPersons"": 2, ""isArchived"": false,
                                ""unitGroup"": { ""id"": ""UG-DBL"", ""type"": ""BedRoom"" },
                                ""status"": { ""isOccupied"": false, ""condition"": ""Dirty"", ""maintenance"": { ""id"": ""M1"", ""type"": ""OutOfService"" } },
                                ""attributes"": [ { ""id"": ""A1"", ""name"": ""Balcony"" } ]
                            },
                            {
                                ""id"": ""U-2"", ""name"": ""1205"", ""description"": ""Suite 1205"", ""maxPersons"": 4, ""isArchived"": false,
                                ""unitGroup"": { ""id"": ""UG-STE"", ""type"": ""BedRoom"" },
                                ""status"": { ""isOccupied"": false, ""condition"": ""Clean"" }
                            },
                            {
                                ""id"": ""U-3"", ""name"": ""999"", ""description"": ""Unassigned"", ""maxPersons"": 2, ""isArchived"": false,
                                ""status"": { ""isOccupied"": false, ""condition"": ""Clean"" }
                            }
                        ],
                        ""count"": 3
                    }");
                }

                if (path == "/rateplan/v1/rate-plans")
                {
                    if (!query.Contains("pageNumber=1")) return MockHttpMessageHandler.NoContent();
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""ratePlans"": [
                            {
                                ""id"": ""RP-DBL"", ""code"": ""BAR-DBL"", ""name"": ""Best Available"", ""description"": ""Base"",
                                ""unitGroup"": { ""id"": ""UG-DBL"" },
                                ""timeSliceDefinition"": { ""id"": ""TS1"", ""name"": ""Overnight"", ""template"": ""OverNight"", ""checkInTime"": ""15:00:00"", ""checkOutTime"": ""11:00:00"" },
                                ""isBookable"": true, ""isDerived"": false, ""derivationLevel"": 0, ""isArchived"": false
                            },
                            {
                                ""id"": ""RP-STE"", ""code"": ""BAR-STE"", ""name"": ""Best Available Suite"", ""description"": ""Base"",
                                ""unitGroup"": { ""id"": ""UG-STE"" },
                                ""timeSliceDefinition"": { ""id"": ""TS1"", ""name"": ""Overnight"", ""template"": ""OverNight"", ""checkInTime"": ""15:00:00"", ""checkOutTime"": ""11:00:00"" },
                                ""isBookable"": true, ""isDerived"": false, ""derivationLevel"": 0, ""isArchived"": false
                            }
                        ],
                        ""count"": 2
                    }");
                }

                if (path == "/rateplan/v1/rate-plans/RP-DBL/rates")
                {
                    if (!query.Contains("pageNumber=1")) return MockHttpMessageHandler.NoContent();
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""rates"": [
                            { ""from"": ""2026-07-15T15:00:00+02:00"", ""to"": ""2026-07-16T11:00:00+02:00"", ""price"": { ""amount"": 120.0, ""currency"": ""EUR"" } },
                            { ""from"": ""2026-07-16T15:00:00+02:00"", ""to"": ""2026-07-17T11:00:00+02:00"", ""price"": { ""amount"": 150.0, ""currency"": ""EUR"" } },
                            { ""from"": ""2026-07-17T15:00:00+02:00"", ""to"": ""2026-07-18T11:00:00+02:00"", ""price"": { ""amount"": 140.0, ""currency"": ""EUR"" } }
                        ],
                        ""count"": 3
                    }");
                }

                if (path == "/rateplan/v1/rate-plans/RP-STE/rates")
                {
                    // Uninitialized rate (price is null)
                    if (!query.Contains("pageNumber=1")) return MockHttpMessageHandler.NoContent();
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""rates"": [
                            { ""from"": ""2026-07-15T15:00:00+02:00"", ""to"": ""2026-07-16T11:00:00+02:00"" }
                        ],
                        ""count"": 1
                    }");
                }

                if (path == "/settings/v1/properties/MUC1/time-slice-definitions")
                {
                    // Simulate missing optional scope -> 403 warning & fallback
                    return MockHttpMessageHandler.Status(HttpStatusCode.Forbidden);
                }

                return MockHttpMessageHandler.Status(HttpStatusCode.NotFound);
            });

            using var provider = new ApaleoHotelDataProvider(
                new ApaleoOptions(),
                CreateCredentials(),
                apiHandler,
                CreateTokenHandler(),
                utcNow: () => FixedNow);

            var result = await provider.GetPropertySnapshotAsync(
                "MUC1",
                new PropertyImportOptions { PreferredLanguage = "de", IncludeTimeSliceDefinitions = true });

            Assert.That(result.IsSuccess, Is.True);
            PropertySnapshot snapshot = result.Value!;

            Assert.That(snapshot.SnapshotSchemaVersion, Is.EqualTo(PropertySnapshot.CurrentSnapshotSchemaVersion));
            Assert.That(snapshot.Name, Is.EqualTo("Alpenhof"));
            Assert.That(snapshot.Description, Is.EqualTo("Stadthotel"));
            Assert.That(snapshot.CurrencyCode, Is.EqualTo("EUR"));
            Assert.That(snapshot.CheckInMinuteOfDay, Is.EqualTo(900));
            Assert.That(snapshot.CheckOutMinuteOfDay, Is.EqualTo(660));
            Assert.That(snapshot.RoomTypes, Has.Count.EqualTo(2));
            Assert.That(snapshot.Units, Has.Count.EqualTo(2));

            RoomTypeSnapshot dbl = snapshot.RoomTypes[0];
            Assert.That(dbl.SuggestedArchetype, Is.EqualTo(RoomArchetype.StandardDouble));
            Assert.That(dbl.BasePriceAmount, Is.EqualTo(140.00m));
            Assert.That(dbl.AttributeTags, Does.Contain("Balcony"));

            RoomTypeSnapshot ste = snapshot.RoomTypes[1];
            Assert.That(ste.SuggestedArchetype, Is.EqualTo(RoomArchetype.Suite));
            Assert.That(ste.BasePriceAmount, Is.Null);

            Assert.That(snapshot.Units[0].FloorHint, Is.EqualTo(2));
            Assert.That(snapshot.Units[0].InitialCondition, Is.EqualTo(UnitCondition.Dirty));
            Assert.That(snapshot.Units[0].InitialMaintenance, Is.EqualTo(MaintenanceState.OutOfService));
            Assert.That(snapshot.Units[1].FloorHint, Is.EqualTo(12));

            // Warnings include 403 optional fallback, uninitialized rate, unassigned unit, and non-BedRoom group
            string joinedWarnings = string.Join("\n", snapshot.Warnings);
            Assert.That(joinedWarnings, Does.Contain("time-slice-definitions"));
            Assert.That(joinedWarnings, Does.Contain("no initialized prices"));
            Assert.That(joinedWarnings, Does.Contain("unassigned"));
            Assert.That(joinedWarnings, Does.Contain("non-BedRoom"));

            // Ensure sensitive legal/financial fields are completely stripped from snapshot JSON
            string snapshotJson = JsonConvert.SerializeObject(snapshot);
            foreach (string forbidden in new[]
            {
                "companyName", "managingDirectors", "commercialRegisterEntry", "taxId", "bankAccount", "paymentTerms",
                "SENSITIVE_COMPANY_LLC", "SENSITIVE_DIRECTOR", "HRB 123456", "DE123456789", "DE89370400440532013000",
                "SENSITIVE_BANK", "SENSITIVE_TERMS"
            })
            {
                Assert.That(snapshotJson, Does.Not.Contain(forbidden));
            }

            Assert.That(apiHandler.Requests, Has.All.Matches<RecordedRequest>(r => r.Method == HttpMethod.Get));
        }

        [Test]
        public async Task GetPropertySnapshotAsync_Parses422ValidationMessages()
        {
            var apiHandler = new MockHttpMessageHandler(req =>
            {
                if (req.RequestUri!.AbsolutePath == "/account/v1/accounts/current")
                {
                    return MockHttpMessageHandler.Status(HttpStatusCode.Forbidden);
                }

                return MockHttpMessageHandler.Json(
                    (HttpStatusCode)422,
                    @"{""messages"":[""Invalid property id format"",""Unknown language code""]}");
            });

            using var provider = new ApaleoHotelDataProvider(
                new ApaleoOptions(),
                CreateCredentials(),
                apiHandler,
                CreateTokenHandler(),
                utcNow: () => FixedNow);

            var result = await provider.GetPropertySnapshotAsync("BAD", new PropertyImportOptions());

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorKind, Is.EqualTo(ProviderErrorKind.ValidationError));
            Assert.That(result.HttpStatusCode, Is.EqualTo(422));
            Assert.That(result.IsRetryable, Is.False);
            Assert.That(result.Message, Does.Contain("Invalid property id format"));
            Assert.That(result.Message, Does.Contain("Unknown language code"));
        }

        [Test]
        public async Task GetPropertySnapshotAsync_FailsForbiddenOnRequiredRatesEndpoint()
        {
            var apiHandler = new MockHttpMessageHandler(req =>
            {
                string path = req.RequestUri!.AbsolutePath;
                if (path == "/account/v1/accounts/current") return MockHttpMessageHandler.NoContent();
                if (path == "/inventory/v1/properties/P1")
                {
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""id"": ""P1"", ""code"": ""P1"", ""name"": { ""en"": ""Test"" },
                        ""location"": { ""addressLine1"": ""A"", ""postalCode"": ""1"", ""city"": ""C"", ""countryCode"": ""DE"" },
                        ""timeZone"": ""UTC"", ""currencyCode"": ""EUR"", ""status"": ""Test""
                    }");
                }

                if (path == "/inventory/v1/unit-groups")
                {
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""unitGroups"": [{ ""id"": ""UG1"", ""code"": ""DBL"", ""name"": ""Double"", ""description"": ""D"", ""memberCount"": 1, ""maxPersons"": 2, ""type"": ""BedRoom"" }],
                        ""count"": 1
                    }");
                }

                if (path == "/inventory/v1/units") return MockHttpMessageHandler.NoContent();
                if (path == "/rateplan/v1/rate-plans")
                {
                    return MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{
                        ""ratePlans"": [{ ""id"": ""RP1"", ""code"": ""BAR"", ""name"": ""BAR"", ""description"": ""B"", ""unitGroup"": { ""id"": ""UG1"" }, ""isBookable"": true, ""isDerived"": false }],
                        ""count"": 1
                    }");
                }

                if (path == "/rateplan/v1/rate-plans/RP1/rates")
                {
                    return MockHttpMessageHandler.Status(HttpStatusCode.Forbidden);
                }

                return MockHttpMessageHandler.NoContent();
            });

            using var provider = new ApaleoHotelDataProvider(
                new ApaleoOptions(),
                CreateCredentials(),
                apiHandler,
                CreateTokenHandler(),
                utcNow: () => FixedNow);

            var result = await provider.GetPropertySnapshotAsync("P1", new PropertyImportOptions());

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorKind, Is.EqualTo(ProviderErrorKind.Forbidden));
            Assert.That(result.Message, Does.Contain("rates.read"));
        }

        [Test]
        public async Task TestConnectionAsync_ReturnsAccountMetadata()
        {
            var apiHandler = new MockHttpMessageHandler(req =>
                MockHttpMessageHandler.Json(HttpStatusCode.OK, @"{""code"":""DEMO-ACC"",""defaultLanguage"":""de""}"));

            using var provider = new ApaleoHotelDataProvider(
                new ApaleoOptions(),
                CreateCredentials(),
                apiHandler,
                CreateTokenHandler());

            var result = await provider.TestConnectionAsync();

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value!.IsConnected, Is.True);
            Assert.That(result.Value.AccountCode, Is.EqualTo("DEMO-ACC"));
            Assert.That(result.Value.DefaultLanguage, Is.EqualTo("de"));
        }

        [Test]
        public async Task LocalDemoHotelDataProvider_ReturnsValidOfflineEurAndGbpSnapshots()
        {
            var provider = new LocalDemoHotelDataProvider();

            var conn = await provider.TestConnectionAsync();
            Assert.That(conn.IsSuccess, Is.True);
            Assert.That(conn.Value!.IsConnected, Is.True);

            var browseAll = await provider.BrowsePropertiesAsync(new PropertyBrowserFilter());
            Assert.That(browseAll.IsSuccess, Is.True);
            Assert.That(browseAll.Value, Has.Count.EqualTo(2));

            var browseGb = await provider.BrowsePropertiesAsync(new PropertyBrowserFilter { CountryCode = "GB" });
            Assert.That(browseGb.IsSuccess, Is.True);
            Assert.That(browseGb.Value, Has.Count.EqualTo(1));
            Assert.That(browseGb.Value![0].ExternalPropertyId, Is.EqualTo("DEMO-BRS"));

            var muc = await provider.GetPropertySnapshotAsync("DEMO-MUC", new PropertyImportOptions());
            Assert.That(muc.IsSuccess, Is.True);
            Assert.That(muc.Value!.SnapshotSchemaVersion, Is.EqualTo(PropertySnapshot.CurrentSnapshotSchemaVersion));
            Assert.That(muc.Value.CurrencyCode, Is.EqualTo("EUR"));
            Assert.That(muc.Value.Location.City, Is.EqualTo("Munich"));
            Assert.That(muc.Value.RoomTypes, Has.Count.EqualTo(5));
            Assert.That(muc.Value.Units, Has.Count.EqualTo(14));
            Assert.That(muc.Value.RoomTypes, Has.All.Matches<RoomTypeSnapshot>(rt => rt.BasePriceAmount.HasValue && rt.BasePriceAmount.Value > 0m));

            // Mutating returned snapshot must not affect future calls
            muc.Value.Units.Clear();
            var mucReloaded = await provider.GetPropertySnapshotAsync("DEMO-MUC", new PropertyImportOptions());
            Assert.That(mucReloaded.Value!.Units, Has.Count.EqualTo(14));

            var brs = await provider.GetPropertySnapshotAsync("DEMO-BRS", new PropertyImportOptions());
            Assert.That(brs.IsSuccess, Is.True);
            Assert.That(brs.Value!.CurrencyCode, Is.EqualTo("GBP"));
            Assert.That(brs.Value.Location.City, Is.EqualTo("Bristol"));
            Assert.That(brs.Value.RoomTypes, Has.Count.EqualTo(4));
            Assert.That(brs.Value.Units, Has.Count.EqualTo(10));
            Assert.That(brs.Value.RoomTypes, Has.All.Matches<RoomTypeSnapshot>(rt => rt.BasePriceAmount.HasValue && rt.BasePriceAmount.Value > 0m));

            var missing = await provider.GetPropertySnapshotAsync("UNKNOWN", new PropertyImportOptions());
            Assert.That(missing.IsSuccess, Is.False);
            Assert.That(missing.ErrorKind, Is.EqualTo(ProviderErrorKind.NotFound));
        }

        [Test]
        public void Mapper_InfersFloorHints_AndResolvesDerivedPricingRule()
        {
            Assert.That(ApaleoToSnapshotMapper.InferFloorHint("101"), Is.EqualTo(1));
            Assert.That(ApaleoToSnapshotMapper.InferFloorHint("204A"), Is.EqualTo(2));
            Assert.That(ApaleoToSnapshotMapper.InferFloorHint("1205"), Is.EqualTo(12));
            Assert.That(ApaleoToSnapshotMapper.InferFloorHint("Room 305"), Is.EqualTo(3));
            Assert.That(ApaleoToSnapshotMapper.InferFloorHint("F3-02"), Is.EqualTo(3));
            Assert.That(ApaleoToSnapshotMapper.InferFloorHint("12"), Is.Null);
            Assert.That(ApaleoToSnapshotMapper.InferFloorHint("Penthouse"), Is.Null);

            var property = new ApaleoPropertyDetailDto
            {
                Id = "P1",
                Code = "P1",
                Name = new Dictionary<string, string> { ["fr"] = "Hotel Test" },
                CurrencyCode = "EUR",
                Status = "Test"
            };
            var groups = new List<ApaleoUnitGroupItemDto>
            {
                new ApaleoUnitGroupItemDto { Id = "UG1", Code = "DLX", Name = "Deluxe Room", MaxPersons = 2, Type = "BedRoom" }
            };
            var ratePlans = new List<ApaleoRatePlanItemDto>
            {
                new ApaleoRatePlanItemDto
                {
                    Id = "RP-DERIVED",
                    Code = "NONREF",
                    UnitGroup = new ApaleoEmbeddedUnitGroupDto { Id = "UG1" },
                    IsDerived = true,
                    IsBookable = true,
                    PricingRule = new ApaleoPricingRuleDto
                    {
                        BaseRatePlan = new ApaleoEmbeddedRatePlanDto { Id = "RP-BASE", Code = "BAR" },
                        Type = "Percent",
                        Value = -10m
                    }
                }
            };
            var rates = new Dictionary<string, IReadOnlyList<ApaleoRateItemDto>>
            {
                ["RP-BASE"] = new List<ApaleoRateItemDto>
                {
                    new ApaleoRateItemDto { Price = new ApaleoMonetaryValueDto { Amount = 200m, Currency = "EUR" } }
                }
            };

            PropertySnapshot snapshot = ApaleoToSnapshotMapper.MapSnapshot(
                property, groups, Array.Empty<ApaleoUnitItemDto>(), ratePlans, rates,
                null, null, null, null, "de", "en", FixedNow);

            Assert.That(snapshot.Name, Is.EqualTo("Hotel Test"));
            Assert.That(snapshot.RoomTypes[0].SuggestedArchetype, Is.EqualTo(RoomArchetype.Deluxe));
            Assert.That(snapshot.RoomTypes[0].BasePriceAmount, Is.EqualTo(180.00m));
        }
    }
}
