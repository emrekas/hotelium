# reports/ArrivalsReportModel
type: object | 1 op

## Fields
- total (integer(int32), req) - Total number for all guests.
- totalAdults (integer(int32), req) - Total number of adults.
- totalChildren (integer(int32), req) - Total number of children.
- travelPurposeBreakdown (array<[TravelPurposeEntry](TravelPurposeEntry.md)>, null) - Breakdown by travel purpose.
- nationalityBreakdown (array<[CountryEntry](CountryEntry.md)>, null) - Breakdown by nationality.
- countryOfResidenceBreakdown (array<[CountryEntry](CountryEntry.md)>, null) - Breakdown by country of residence.

Used by (response): [ReportsReportsArrivalsGet](../../ops/reports/ReportsReportsArrivalsGet.md)
