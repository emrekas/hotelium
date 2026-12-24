# settings/CreateCityTaxModel
type: object | 1 op

## Fields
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
- subcategories (array<[CityTaxSubcategoryModel](CityTaxSubcategoryModel.md)>, null) - Additional subcategories for different age groups that are eligible for a reduced city tax. Can only be set if the type is 'PerPersonPerNight', 'PercentOfGross', 'PerPersonPerNightBasedOnNetPrice' or 'PerPersonPerNightBasedOnGrossPrice'
- pricingRules (array<[CityTaxPricingRuleModel](CityTaxPricingRuleModel.md)>, null) - Additional set of rules where you can set a fixed city tax value based on the accommodation cost. Only set if the type is 'PerPersonPerNightBasedOnNetPrice' or 'PerPersonPerNightBasedOnGrossPrice'
- ignoredFor (array<[CityTaxConfigModel](CityTaxConfigModel.md)>, null) - The list of rules to define which charges this tax is ignored for

Used by (request): [SettingsCity-taxPost](../../ops/settings/SettingsCity-taxPost.md)
