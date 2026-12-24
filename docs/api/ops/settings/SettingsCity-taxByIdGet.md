# GET /settings/v1/city-tax/{id}
SettingsCity-taxByIdGet | service: settings | tag: CityTax | kind: read
Summary: Get a specific city tax.
Get a specific city tax.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.city_taxes.read

## Parameters
- id (path, string, req) - The ID of the city tax.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)

## Responses
200 Success. -> [CityTaxModel](../../schemas/settings/CityTaxModel.md)
- id (string, req) - The ID of this city tax
- code (string, req) - The code for the city tax
- name (map<string,string>, req) - The name of the city tax, as displayed to guests on invoice, offer, etc.
- description (map<string,string>, req) - The description of the city tax, as displayed to guests.
- propertyId (string, req) - The ID of the property for which the city tax was created
- type (string, req) enum: PercentOfGross|PercentOfNet|PerRoomPerNight|PerPersonPerNight|PerPersonPerNightBasedOnNetPrice|PerPersonPerNightBasedOnGrossPrice - The base on which the city tax is calculated.
- taxHandlingType (string, req) enum: BeforeTax|AfterTax - How to treat the calculated city tax: as before tax or after tax
- value (number(double), req) - Depending on the type, the percent or multiplier used to calculate city tax
- limit (integer(int32), null) - If set, limits the calculation of the city tax to the specified number of time slices, starting from the beginning. If not set, the city tax will be calculated for the whole stay.
- subcategories (array<[CityTaxSubcategoryModel](../../schemas/settings/CityTaxSubcategoryModel.md)>, null) - Additional subcategories for different age groups that are eligible for a reduced city tax. Only set if the type is 'PerPersonPerNight', 'PercentOfGross', 'PerPersonPerNightBasedOnNetPrice' or 'PerPersonPerNightBasedOnGrossPrice'
  - name (map<string,string>, req) - The name of the city tax subcategory
  - value (number(double), req) - Fixed value of the tax for this age category
  - age ([CityTaxSubcategoryAgeModel](../../schemas/settings/CityTaxSubcategoryAgeModel.md), req)
- pricingRules (array<[CityTaxPricingRuleModel](../../schemas/settings/CityTaxPricingRuleModel.md)>, null) - Additional set of rules where you can set a fixed city tax value based on the accommodation cost. Only set if the type is 'PerPersonPerNightBasedOnNetPrice' or 'PerPersonPerNightBasedOnGrossPrice'
  - value (number(double), req) - Fixed value of the tax for the price of up to the MaxPrice
  - maxPrice (number(double), req) - The maximum price this rule applies to (inclusive)
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - Specifies which VAT applies.
- priority (integer(int32), req) [range 1..] - Order in which city taxes should be applied. Lower numbers are applied first
- includeCityTaxInRateAmount (boolean, req) - Whether city tax is included in the rate, or added on top of it. Default is `false`
- ignoredFor (array<[CityTaxConfigModel](../../schemas/settings/CityTaxConfigModel.md)>, null) - The list of rules to define which charges this tax is ignored for
  - distributionChannel ([DistributionChannelTaxConfigModel](../../schemas/settings/DistributionChannelTaxConfigModel.md))

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CityTaxModel](../../schemas/settings/CityTaxModel.md) ; needs: id <- [SettingsCity-taxGet](SettingsCity-taxGet.md), [SettingsCity-taxPost](SettingsCity-taxPost.md)
