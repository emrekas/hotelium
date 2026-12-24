# GET /settings/v1/city-tax
SettingsCity-taxGet | service: settings | tag: CityTax | kind: read
Summary: Get all city taxes.
Get the list of all city taxes.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.city_taxes.read

## Parameters
- propertyId (query, string, opt) - Filter by the specified property

## Responses
200 Success. -> [CityTaxListModel](../../schemas/settings/CityTaxListModel.md)
- cityTaxes (array<[CityTaxItemModel](../../schemas/settings/CityTaxItemModel.md)>, req) - List of city taxes
  - id (string, req) - The ID of this city tax
  - code (string, req) - The code for the city tax
  - name (string, req) [len 1..] - The name of the city tax
  - description (string, req) [len 1..] - The description of the city tax
  - propertyId (string, req) - The ID of the property for which the city tax was created
  - type (string, req) enum: PercentOfGross|PercentOfNet|PerRoomPerNight|PerPersonPerNight|PerPersonPerNightBasedOnNetPrice|PerPersonPerNightBasedOnGrossPrice - The base on which the city tax is calculated
  - taxHandlingType (string, req) enum: BeforeTax|AfterTax - How to treat the calculated city tax: as before tax or after tax
  - value (number(double), req) - Depending on the type, the percent or multiplier used to calculate city tax
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - Specifies which VAT applies.
  - priority (integer(int32), req) - Order in which city taxes should be applied. Lower numbers are applied first
  - includeCityTaxInRateAmount (boolean, req) - Whether city tax is included in the rate, or added on top of it. Default is `false`
- count (integer(int64), req) - Total count of items
204 No city taxes found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CityTaxListModel](../../schemas/settings/CityTaxListModel.md) ; feeds: [SettingsCity-taxByIdDelete](SettingsCity-taxByIdDelete.md), [SettingsCity-taxByIdGet](SettingsCity-taxByIdGet.md), [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md)
