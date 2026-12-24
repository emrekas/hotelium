using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Hotelium.Infrastructure.Apaleo
{
    // Contract A (External Apaleo read-only DTOs) — strictly internal to Hotelium.Infrastructure.Apaleo.
    // Legal/financial fields (companyName, managingDirectors, commercialRegisterEntry, taxId, bankAccount,
    // paymentTerms) and guest/reservation PII are intentionally omitted so they are never materialized or retained.

    internal sealed class ApaleoAccountDto
    {
        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("defaultLanguage")]
        public string? DefaultLanguage { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    internal sealed class ApaleoAddressDto
    {
        [JsonProperty("addressLine1")]
        public string? AddressLine1 { get; set; }

        [JsonProperty("addressLine2")]
        public string? AddressLine2 { get; set; }

        [JsonProperty("postalCode")]
        public string? PostalCode { get; set; }

        [JsonProperty("city")]
        public string? City { get; set; }

        [JsonProperty("regionCode")]
        public string? RegionCode { get; set; }

        [JsonProperty("countryCode")]
        public string? CountryCode { get; set; }
    }

    internal sealed class ApaleoPropertyListDto
    {
        [JsonProperty("properties")]
        public List<ApaleoPropertyItemDto>? Properties { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoPropertyItemDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("location")]
        public ApaleoAddressDto? Location { get; set; }

        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }

        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("isArchived")]
        public bool IsArchived { get; set; }
    }

    internal sealed class ApaleoPropertyDetailDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public Dictionary<string, string>? Name { get; set; }

        [JsonProperty("description")]
        public Dictionary<string, string>? Description { get; set; }

        [JsonProperty("location")]
        public ApaleoAddressDto? Location { get; set; }

        [JsonProperty("timeZone")]
        public string? TimeZone { get; set; }

        [JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }

        [JsonProperty("status")]
        public string? Status { get; set; }

        [JsonProperty("isArchived")]
        public bool IsArchived { get; set; }
    }

    internal sealed class ApaleoEmbeddedPropertyDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }
    }

    internal sealed class ApaleoEmbeddedUnitGroupDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    internal sealed class ApaleoUnitGroupListDto
    {
        [JsonProperty("unitGroups")]
        public List<ApaleoUnitGroupItemDto>? UnitGroups { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoUnitGroupItemDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("memberCount")]
        public int MemberCount { get; set; }

        [JsonProperty("maxPersons")]
        public int? MaxPersons { get; set; }

        [JsonProperty("rank")]
        public int? Rank { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("property")]
        public ApaleoEmbeddedPropertyDto? Property { get; set; }
    }

    internal sealed class ApaleoUnitListDto
    {
        [JsonProperty("units")]
        public List<ApaleoUnitItemDto>? Units { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoUnitItemDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("property")]
        public ApaleoEmbeddedPropertyDto? Property { get; set; }

        [JsonProperty("unitGroup")]
        public ApaleoEmbeddedUnitGroupDto? UnitGroup { get; set; }

        [JsonProperty("status")]
        public ApaleoUnitItemStatusDto? Status { get; set; }

        [JsonProperty("maxPersons")]
        public int MaxPersons { get; set; }

        [JsonProperty("isArchived")]
        public bool IsArchived { get; set; }

        [JsonProperty("attributes")]
        public List<ApaleoUnitAttributeDto>? Attributes { get; set; }
    }

    internal sealed class ApaleoUnitItemStatusDto
    {
        [JsonProperty("isOccupied")]
        public bool IsOccupied { get; set; }

        [JsonProperty("condition")]
        public string? Condition { get; set; }

        [JsonProperty("maintenance")]
        public ApaleoUnitItemMaintenanceDto? Maintenance { get; set; }
    }

    internal sealed class ApaleoUnitItemMaintenanceDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }
    }

    internal sealed class ApaleoUnitAttributeDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }
    }

    internal sealed class ApaleoUnitAttributeDefinitionListDto
    {
        [JsonProperty("unitAttributes")]
        public List<ApaleoUnitAttributeDto>? UnitAttributes { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoTimeSliceDefinitionListDto
    {
        [JsonProperty("timeSliceDefinitions")]
        public List<ApaleoTimeSliceDefinitionDto>? TimeSliceDefinitions { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoTimeSliceDefinitionDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("template")]
        public string? Template { get; set; }

        [JsonProperty("checkInTime")]
        public string? CheckInTime { get; set; }

        [JsonProperty("checkOutTime")]
        public string? CheckOutTime { get; set; }

        [JsonProperty("isUsed")]
        public bool IsUsed { get; set; }
    }

    internal sealed class ApaleoRatePlanListDto
    {
        [JsonProperty("ratePlans")]
        public List<ApaleoRatePlanItemDto>? RatePlans { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoRatePlanItemDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("property")]
        public ApaleoEmbeddedPropertyDto? Property { get; set; }

        [JsonProperty("unitGroup")]
        public ApaleoEmbeddedUnitGroupDto? UnitGroup { get; set; }

        [JsonProperty("channelCodes")]
        public List<string>? ChannelCodes { get; set; }

        [JsonProperty("promoCodes")]
        public List<string>? PromoCodes { get; set; }

        [JsonProperty("timeSliceDefinition")]
        public ApaleoTimeSliceDefinitionDto? TimeSliceDefinition { get; set; }

        [JsonProperty("isBookable")]
        public bool IsBookable { get; set; }

        [JsonProperty("isSubjectToCityTax")]
        public bool IsSubjectToCityTax { get; set; }

        [JsonProperty("pricingRule")]
        public ApaleoPricingRuleDto? PricingRule { get; set; }

        [JsonProperty("isDerived")]
        public bool IsDerived { get; set; }

        [JsonProperty("derivationLevel")]
        public int DerivationLevel { get; set; }

        [JsonProperty("ratesRange")]
        public ApaleoRatesRangeDto? RatesRange { get; set; }

        [JsonProperty("isArchived")]
        public bool? IsArchived { get; set; }
    }

    internal sealed class ApaleoEmbeddedRatePlanDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("isSubjectToCityTax")]
        public bool IsSubjectToCityTax { get; set; }
    }

    internal sealed class ApaleoPricingRuleDto
    {
        [JsonProperty("baseRatePlan")]
        public ApaleoEmbeddedRatePlanDto? BaseRatePlan { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("value")]
        public decimal? Value { get; set; }
    }

    internal sealed class ApaleoRatesRangeDto
    {
        [JsonProperty("from")]
        public string? From { get; set; }

        [JsonProperty("to")]
        public string? To { get; set; }
    }

    internal sealed class ApaleoRateListDto
    {
        [JsonProperty("rates")]
        public List<ApaleoRateItemDto>? Rates { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoRateItemDto
    {
        [JsonProperty("from")]
        public DateTimeOffset? From { get; set; }

        [JsonProperty("to")]
        public DateTimeOffset? To { get; set; }

        [JsonProperty("price")]
        public ApaleoMonetaryValueDto? Price { get; set; }

        [JsonProperty("includedServicesPrice")]
        public ApaleoMonetaryValueDto? IncludedServicesPrice { get; set; }
    }

    internal sealed class ApaleoMonetaryValueDto
    {
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("currency")]
        public string? Currency { get; set; }
    }

    internal sealed class ApaleoServiceListDto
    {
        [JsonProperty("services")]
        public List<ApaleoServiceItemDto>? Services { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoServiceItemDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("code")]
        public string? Code { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("names")]
        public Dictionary<string, string>? Names { get; set; }

        [JsonProperty("descriptions")]
        public Dictionary<string, string>? Descriptions { get; set; }

        [JsonProperty("serviceType")]
        public string? ServiceType { get; set; }

        [JsonProperty("defaultGrossPrice")]
        public ApaleoMonetaryValueDto? DefaultGrossPrice { get; set; }
    }

    internal sealed class ApaleoMaintenanceListDto
    {
        [JsonProperty("maintenances")]
        public List<ApaleoMaintenanceItemDto>? Maintenances { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }

    internal sealed class ApaleoMaintenanceItemDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("unit")]
        public ApaleoEmbeddedUnitDto? Unit { get; set; }

        [JsonProperty("from")]
        public DateTimeOffset? From { get; set; }

        [JsonProperty("to")]
        public DateTimeOffset? To { get; set; }

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }
    }

    internal sealed class ApaleoEmbeddedUnitDto
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("description")]
        public string? Description { get; set; }

        [JsonProperty("unitGroupId")]
        public string? UnitGroupId { get; set; }
    }

    internal sealed class ApaleoMessageItemCollectionDto
    {
        [JsonProperty("messages")]
        public List<string>? Messages { get; set; }
    }
}
