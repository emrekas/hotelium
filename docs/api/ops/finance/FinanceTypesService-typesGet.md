# GET /finance/v1/types/service-types
FinanceTypesService-typesGet | service: finance | tag: Types | kind: read
Summary: Returns a list of all supported service types.
Returns a list of all supported service types.
Auth: none declared | fine-grained permission: core.types.read

## Responses
200 Success. -> [ServiceTypeListModel](../../schemas/finance/ServiceTypeListModel.md)
- serviceTypes (array<string>, req) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - List of supported payment methods.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ServiceTypeListModel](../../schemas/finance/ServiceTypeListModel.md)
