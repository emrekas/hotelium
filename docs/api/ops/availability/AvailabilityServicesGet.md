# GET /availability/v1/services
AvailabilityServicesGet | service: availability | tag: Availability | kind: read
Summary: Get a list of all available services in a property
Get the list of available services for a specific property and time period.
Auth: oauth2, any of scopes: availability.read, admin | fine-grained permission: core.services_availability.read

## Parameters
- propertyId (query, string, req) - The property id
- from (query, string(date), req) - First day of the requested time period. The given day will be included in the response.
- to (query, string(date), req) - Last day of the requested time period. The given day will be included in the response.
- timeSliceTemplate (query, string, opt) enum: DayUse|OverNight - The time slice template, defaults to 'over night'
- timeSliceDefinitionIds (query, array<string>, opt) - The time slice definition ids
- channelCodes (query, array<string>, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel code used to filter the services
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Return all available services. -> [AvailableServiceListModel](../../schemas/availability/AvailableServiceListModel.md)
- timeSlices (array<[ServiceAvailabilityTimeSliceItemModel](../../schemas/availability/ServiceAvailabilityTimeSliceItemModel.md)>, req) - List of time slices
  - from (string(date-time), req) - Date and time the time slice begins
  - to (string(date-time), req) - Date and time the time slice ends
  - services (array<[ServiceAvailabilityItemModel](../../schemas/availability/ServiceAvailabilityItemModel.md)>, req) - List of services availabilities for this time slice
- count (integer(int64), req) - Total count of items
204 There are no available services matching your criteria.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [AvailableServiceListModel](../../schemas/availability/AvailableServiceListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
