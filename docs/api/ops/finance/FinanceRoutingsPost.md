# POST /finance/v1/routings
FinanceRoutingsPost | service: finance | tag: Routing | kind: write
Summary: Create a routing.
Auth: oauth2, any of scopes: routings.create, routings.manage, admin | fine-grained permission: core.routings.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateRoutingModel](../../schemas/finance/CreateRoutingModel.md)
- bookingId (string, req) - The ID of the booking
- propertyId (string, req) - The ID of the property
- filter ([CreateRoutingFilterModel](../../schemas/finance/CreateRoutingFilterModel.md))
  - folioIds (array<string>, null) - The folio ids to filter by
  - subAccountIds (array<string>, null) - The subaccount ids to filter by
  - serviceTypes (array<string>, null) enum: Other|Accommodation|FoodAndBeverages|CancellationFees|NoShow|CityTax|SecondCityTax|LocalTax|ConsumptionTax - The service types to filter by
  - serviceIds (array<string>, null) - The service ids to filter by
  - from (string(date), null) - The start date to filter by
  - to (string(date), null) - The end date to filter by
- destinationFolioId (string, req) - The ID of the destination folio

## Responses
201 Routing successfully created. -> [RoutingCreatedModel](../../schemas/finance/RoutingCreatedModel.md) [headers: Location]
- id (string, req) - The ID of the routing

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateRoutingModel](../../schemas/finance/CreateRoutingModel.md), [RoutingCreatedModel](../../schemas/finance/RoutingCreatedModel.md) ; needs: body.bookingId <- [BookingBookings$forcePost](../booking/BookingBookings_forcePost.md), [BookingBookingsGet](../booking/BookingBookingsGet.md), [BookingBookingsPost](../booking/BookingBookingsPost.md); body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [FinanceRoutingsByIdDelete](FinanceRoutingsByIdDelete.md), [FinanceRoutingsByIdGet](FinanceRoutingsByIdGet.md), [FinanceRoutingsByIdPatch](FinanceRoutingsByIdPatch.md)
