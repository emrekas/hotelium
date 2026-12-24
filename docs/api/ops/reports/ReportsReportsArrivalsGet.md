# GET /reports/v1/reports/arrivals
ReportsReportsArrivalsGet | service: reports | tag: Reports | kind: read
Summary: Returns the number of arrivals in a month for a property
Returns number of arriving guests for a property for a certain month. Only over-night time slices are considered.
Includes statistical information on purpose of travel, and nationality. The data is taken from the primary guest only.
The status considered are: in-house, confirmed, and checked out.
Auth: oauth2, any of scopes: reports.read, admin | fine-grained permission: core.arrivals_reports.read

## Parameters
- propertyId (query, string, req) - Requested property.
- month (query, integer(int32), req) - Requested month for the report.
- year (query, integer(int32), req) - Requested year for the report.

## Responses
200 -> [ArrivalsReportModel](../../schemas/reports/ArrivalsReportModel.md)
- total (integer(int32), req) - Total number for all guests.
- totalAdults (integer(int32), req) - Total number of adults.
- totalChildren (integer(int32), req) - Total number of children.
- travelPurposeBreakdown (array<[TravelPurposeEntry](../../schemas/reports/TravelPurposeEntry.md)>, null) - Breakdown by travel purpose.
  - purpose (string, null) enum: Business|Leisure
  - number (integer(int32), req)
  - percent (number(double), req)
  - reservationIds (array<string>, null)
- nationalityBreakdown (array<[CountryEntry](../../schemas/reports/CountryEntry.md)>, null) - Breakdown by nationality.
  - countryCode (string, null) - 2 letter ISO country code
  - number (integer(int32), req)
  - percent (number(double), req)
  - reservationIds (array<string>, null)
- countryOfResidenceBreakdown (array<[CountryEntry](../../schemas/reports/CountryEntry.md)>, null) - Breakdown by country of residence.
  - countryCode (string, null) - 2 letter ISO country code
  - number (integer(int32), req)
  - percent (number(double), req)
  - reservationIds (array<string>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ArrivalsReportModel](../../schemas/reports/ArrivalsReportModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
