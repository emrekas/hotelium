# GET /reports/v1/reports/revenues
ReportsReportsRevenuesGet | service: reports | tag: Reports | kind: read
Summary: Returns the revenues report for a property
Auth: oauth2, any of scopes: reports.read, admin | fine-grained permission: core.revenues_reports.read

## Parameters
- propertyId (query, string, req) - Property ID
- from (query, string(date), req) - The inclusive start date of the interval.
- to (query, string(date), req) - The exclusive end date of the interval. The interval is limited to one year.
- languageCode (query, string, opt) - The language for the the report

## Responses
200 -> [RevenuesReportItemModel](../../schemas/reports/RevenuesReportItemModel.md)
- account ([ExportAccountModel](../../schemas/reports/ExportAccountModel.md), req)
  - name (string, req) [len 1..] - The account name
  - number (string, req) [len 1..] - The account number
  - parentNumber (string, null) - The number of the parent account
  - type (string, req) enum: Revenues|Payments|Liabilities|Receivables|Vat|House|AccountsReceivable|CityTaxes|TransitoryItems|VatOnLiabilities|LossOfAccountsReceivable|SecondCityTax|GuestLevies - The account type
- netAmount ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- grossAmount ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- children (array<[RevenuesReportItemModel](../../schemas/reports/RevenuesReportItemModel.md)>, null) - Child accounts of this account (circular)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RevenuesReportItemModel](../../schemas/reports/RevenuesReportItemModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
