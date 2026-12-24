# finance/CreateRoutingFilterModel
type: object | 1 op

## Fields
- folioIds (array<string>, null) - The folio ids to filter by
- subAccountIds (array<string>, null) - The subaccount ids to filter by
- serviceTypes (array<string>, null) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The service types to filter by
- serviceIds (array<string>, null) - The service ids to filter by
- from (string(date), null) - The start date to filter by
- to (string(date), null) - The end date to filter by

Nested in: [CreateRoutingModel](CreateRoutingModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/CreateRoutingFilterModel`
