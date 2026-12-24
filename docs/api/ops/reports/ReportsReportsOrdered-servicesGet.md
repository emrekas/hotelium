# GET /reports/v1/reports/ordered-services
ReportsReportsOrdered-servicesGet | service: reports | tag: Reports | kind: read
Summary: List of ordered services
Returns a list of ordered services per day with information about the guest and the reservation this service was ordered for.
Auth: oauth2, any of scopes: reports.read, admin | fine-grained permission: core.ordered_services_reports.read

## Parameters
- propertyId (query, string, req) - Property Id
- serviceIds (query, array<string>, req) - Service ids the report should be generated for
- from (query, string(date), req) - The inclusive start date of the interval.
- to (query, string(date), req) - The exclusive end date of the interval.

## Responses
200 -> [OrderedServicesListModel](../../schemas/reports/OrderedServicesListModel.md)
- orderedServices (array<[OrderedServicesItemModel](../../schemas/reports/OrderedServicesItemModel.md)>, req) - List of ordered services
  - id (string, req) - The service id
  - code (string, req) - The code for the service
  - name (string, req) [len 1..] - The name for the service
  - serviceDate (string(date), req) - The date this service is delivered
  - count (integer(int32), req) - The count of services ordered
  - guest ([OrderedServicesGuestModel](../../schemas/reports/OrderedServicesGuestModel.md))
  - reservation ([OrderedServicesReservationModel](../../schemas/reports/OrderedServicesReservationModel.md), req)
  - unit ([OrderedServicesUnitModel](../../schemas/reports/OrderedServicesUnitModel.md))
  - unitGroup ([OrderedServicesUnitGroupModel](../../schemas/reports/OrderedServicesUnitGroupModel.md), req)
- count (integer(int64), req) - Total count of items
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [OrderedServicesListModel](../../schemas/reports/OrderedServicesListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md); serviceIds <- [RateplanServicesGet](../rateplan/RateplanServicesGet.md), [RateplanServicesPost](../rateplan/RateplanServicesPost.md)
