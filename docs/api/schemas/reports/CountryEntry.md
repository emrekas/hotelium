# reports/CountryEntry
type: object | 1 op

## Fields
- countryCode (string, null) - 2 letter ISO country code
- number (integer(int32), req)
- percent (number(double), req)
- reservationIds (array<string>, null)

Nested in: [ArrivalsReportModel](ArrivalsReportModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/CountryEntry`
