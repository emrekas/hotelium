# finance/RoutingFilterModel
type: object | 2 ops

## Fields
- folioIds (array<string>, null) - The folio ids filter
- subAccounts (array<[RoutingSubAccountModel](RoutingSubAccountModel.md)>, null) - The subaccounts filter
- serviceTypes (array<string>, null) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The service types filter
- services (array<[RoutingServiceModel](RoutingServiceModel.md)>, null) - The services filter
- from (string(date), null) - The start date filter
- to (string(date), null) - The end date filter

Nested in: [RoutingModel](RoutingModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/RoutingFilterModel`
