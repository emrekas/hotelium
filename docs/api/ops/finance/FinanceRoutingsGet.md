# GET /finance/v1/routings
FinanceRoutingsGet | service: finance | tag: Routing | kind: read
Summary: Get all routings.
Auth: oauth2, any of scopes: routings.read, setup.read, setup.manage, admin | fine-grained permission: core.routings.read

## Parameters
- routingIds (query, array<string>, opt) - Return routings with any of the specified ids
- bookingIds (query, array<string>, opt) - Return routings within any of the specified bookings
- propertyIds (query, array<string>, opt) - Return routings within any of the specified properties
- sourceFolioIds (query, array<string>, opt) - Return routings with any of the specified folios as a source
- destinationFolioIds (query, array<string>, opt) - Return routings with any of the specified folios as destination
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Success. -> [RoutingListModel](../../schemas/finance/RoutingListModel.md)
- routings (array<[RoutingModel](../../schemas/finance/RoutingModel.md)>, req) - The list of routings
  - id (string, req) - The ID of the routing
  - bookingId (string, req) - The ID of the booking
  - propertyId (string, req) - The ID of the property
  - filter ([RoutingFilterModel](../../schemas/finance/RoutingFilterModel.md))
  - destinationFolio ([RoutingFolioModel](../../schemas/finance/RoutingFolioModel.md), req)
  - actions (array<[ActionModel[RoutingAction,NotAllowedRoutingActionReason]](../../schemas/finance/ActionModel_RoutingAction_NotAllowedRoutingActionReason.md)>, null) - The list of actions for this routing
- count (integer(int64), req) - Total count of items
204 No routings could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [RoutingListModel](../../schemas/finance/RoutingListModel.md) ; feeds: [FinanceRoutingsByIdDelete](FinanceRoutingsByIdDelete.md), [FinanceRoutingsByIdGet](FinanceRoutingsByIdGet.md), [FinanceRoutingsByIdPatch](FinanceRoutingsByIdPatch.md)
