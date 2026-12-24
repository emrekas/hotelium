# finance/ServiceTypeListModel
type: object | 1 op

## Fields
- serviceTypes (array<string>, req) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - List of supported payment methods.

Example: {"serviceTypes":["Other","Accommodation","FoodAndBeverages","CancellationFees","NoShow","CityTax","SecondCityTax","LocalTax","ConsumptionTax"]}

Used by (response): [FinanceTypesService-typesGet](../../ops/finance/FinanceTypesService-typesGet.md)
