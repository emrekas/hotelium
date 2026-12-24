# GET /finance/v1/routings/{id}
FinanceRoutingsByIdGet | service: finance | tag: Routing | kind: read
Summary: Get a specific routing.
Auth: oauth2, any of scopes: routings.read, setup.read, setup.manage, admin | fine-grained permission: core.routings.read

## Parameters
- id (path, string, req) - The id of the routing.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Success. -> [RoutingModel](../../schemas/finance/RoutingModel.md)
- id (string, req) - The ID of the routing
- bookingId (string, req) - The ID of the booking
- propertyId (string, req) - The ID of the property
- filter ([RoutingFilterModel](../../schemas/finance/RoutingFilterModel.md))
  - folioIds (array<string>, null) - The folio ids filter
  - subAccounts (array<[RoutingSubAccountModel](../../schemas/finance/RoutingSubAccountModel.md)>, null) - The subaccounts filter
  - serviceTypes (array<string>, null) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The service types filter
  - services (array<[RoutingServiceModel](../../schemas/finance/RoutingServiceModel.md)>, null) - The services filter
  - from (string(date), null) - The start date filter
  - to (string(date), null) - The end date filter
- destinationFolio ([RoutingFolioModel](../../schemas/finance/RoutingFolioModel.md), req)
  - id (string, req) - The ID of the folio
  - debitorType (string, null) enum: Booker|PrimaryGuest|Company|AdditionalGuest|Property - The debitor type of the folio
- actions (array<[ActionModel[RoutingAction,NotAllowedRoutingActionReason]](../../schemas/finance/ActionModel_RoutingAction_NotAllowedRoutingActionReason.md)>, null) - The list of actions for this routing
  - action (string, req) enum: Delete|Modify
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedRoutingActionReason]](../../schemas/finance/ActionReasonModel_NotAllowedRoutingActionReason.md)>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RoutingModel](../../schemas/finance/RoutingModel.md) ; needs: id <- [FinanceRoutingsGet](FinanceRoutingsGet.md), [FinanceRoutingsPost](FinanceRoutingsPost.md)
