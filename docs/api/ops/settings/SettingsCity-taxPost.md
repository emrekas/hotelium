# POST /settings/v1/city-tax
SettingsCity-taxPost | service: settings | tag: CityTax | kind: write
Summary: Create a city tax.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.city_taxes.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateCityTaxModel](../../schemas/settings/CreateCityTaxModel.md)
- name (map<string,string>, req) - The name of the city tax, as displayed to guests on invoice, offer, etc. Typical names are city tax or tourist tax.
- description (map<string,string>, req) - The description of the city tax, as displayed to guests. Add information on when it applies, and how it is calculated.
- propertyId (string, req) - The ID of the property for which the city tax is created
- type (string, req) enum: PercentOfGross|PercentOfNet|PerRoomPerNight|PerPersonPerNight|PerPersonPerNightBasedOnNetPrice|PerPersonPerNightBasedOnGrossPrice - The base on which the city tax is calculated.
- taxHandlingType (string, req) enum: BeforeTax|AfterTax - How to treat the calculated city tax: as before tax or after tax
- value (number(double), req) [range 0..] - Depending on the type, the percent or multiplier used to calculate city tax
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - If the city tax is subject to VAT, specify which VAT applies. If not, specify 'Without'.
- code (string, null) - The code for the city tax
- priority (integer(int32), null) - Order in which city taxes should be applied. Lower numbers are applied first. If not provided tax receives priority of existing tax priority + 1, or 1 if no other city tax for this property exists.
- includeCityTaxInRateAmount (boolean, null) - Whether city tax is included in the rate, or added on top of it. Default is `false`
- limit (integer(int32), null) - If set, limits the calculation of the city tax to the specified number of time slices, starting from the beginning. If not set, the city tax will be calculated for the whole stay.
- subcategories (array<[CityTaxSubcategoryModel](../../schemas/settings/CityTaxSubcategoryModel.md)>, null) - Additional subcategories for different age groups that are eligible for a reduced city tax. Can only be set if the type is 'PerPersonPerNight', 'PercentOfGross', 'PerPersonPerNightBasedOnNetPrice' or 'PerPersonPerNightBasedOnGrossPrice'
  - name (map<string,string>, req) - The name of the city tax subcategory
  - value (number(double), req) - Fixed value of the tax for this age category
  - age ([CityTaxSubcategoryAgeModel](../../schemas/settings/CityTaxSubcategoryAgeModel.md), req)
- pricingRules (array<[CityTaxPricingRuleModel](../../schemas/settings/CityTaxPricingRuleModel.md)>, null) - Additional set of rules where you can set a fixed city tax value based on the accommodation cost. Only set if the type is 'PerPersonPerNightBasedOnNetPrice' or 'PerPersonPerNightBasedOnGrossPrice'
  - value (number(double), req) - Fixed value of the tax for the price of up to the MaxPrice
  - maxPrice (number(double), req) - The maximum price this rule applies to (inclusive)
- ignoredFor (array<[CityTaxConfigModel](../../schemas/settings/CityTaxConfigModel.md)>, null) - The list of rules to define which charges this tax is ignored for
  - distributionChannel ([DistributionChannelTaxConfigModel](../../schemas/settings/DistributionChannelTaxConfigModel.md))

## Responses
201 City tax successfully created. -> [CityTaxCreatedModel](../../schemas/settings/CityTaxCreatedModel.md) [headers: Location]
- id (string, req) - The city tax ID

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CityTaxCreatedModel](../../schemas/settings/CityTaxCreatedModel.md), [CreateCityTaxModel](../../schemas/settings/CreateCityTaxModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [SettingsCity-taxByIdDelete](SettingsCity-taxByIdDelete.md), [SettingsCity-taxByIdGet](SettingsCity-taxByIdGet.md), [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md)
