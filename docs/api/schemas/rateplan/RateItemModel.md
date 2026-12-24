# rateplan/RateItemModel
type: object | 1 op

## Fields
- from (string(date-time), req) - Date and time the rate begins
- to (string(date-time), req) - Date and time the rate ends
- price ([MonetaryValueModel](MonetaryValueModel.md))
- includedServicesPrice ([MonetaryValueModel](MonetaryValueModel.md))
- calculatedPrices (array<[CalculatedRateModel](CalculatedRateModel.md)>, null) - A list of prices for occupancies 2 or higher. Only set, if the rate plan defines surcharges for different occupancies
- restrictions ([RateRestrictionsModel](RateRestrictionsModel.md))

Nested in: [RateListModel](RateListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/RateItemModel`
