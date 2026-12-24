# finance/RoutingModel
type: object | 2 ops

## Fields
- id (string, req) - The ID of the routing
- bookingId (string, req) - The ID of the booking
- propertyId (string, req) - The ID of the property
- filter ([RoutingFilterModel](RoutingFilterModel.md))
- destinationFolio ([RoutingFolioModel](RoutingFolioModel.md), req)
- actions (array<[ActionModel[RoutingAction,NotAllowedRoutingActionReason]](ActionModel_RoutingAction_NotAllowedRoutingActionReason.md)>, null) - The list of actions for this routing

Example: {"bookingId":"XPGMSXGF","destinationFolio":{"debitorType":"PrimaryGuest","id":"XPGMSXGF-2-1"},"filter":{"folioIds":["XPGMSXGF-1-1"],"serviceTypes":["Accommodation","FoodAndBeverages"],"services":[{"id":"MUC-BRK","name":"Breakfast"}],"subAccounts":[{"id":"MUC-REST","name":"Accommodation"}]},"id":"PKLJUASV","propertyId":"MUC"}

Used by (response): [FinanceRoutingsByIdGet](../../ops/finance/FinanceRoutingsByIdGet.md)
Nested in: [RoutingListModel](RoutingListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/RoutingModel`
