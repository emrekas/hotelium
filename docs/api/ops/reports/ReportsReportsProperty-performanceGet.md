# GET /reports/v1/reports/property-performance
ReportsReportsProperty-performanceGet | service: reports | tag: Reports | kind: read
Summary: Returns the property performance report which includes the ADR and the RevPAR for each business day.
The property performance API return you key performance indicator for the selected property like occupancy, ADR and RevPAR.
It only considers the originally booked amounts for sold units excluding any additional services or manually posted charges
or allowances. The results can be filterd to only show you data for a certain part of the business. For example you can exclude
day-use reservations or complimentary rate plans.
Auth: oauth2, any of scopes: reports.read, admin | fine-grained permission: core.property_performance_reports.read

## Parameters
- propertyId (query, string, req) - The ID of the property
- from (query, string(date), req) - The inclusive start date of the interval
- to (query, string(date), req) - The inclusive end date of the interval
- companyIds (query, array<string>, opt) - The company IDs used to filter the retrieved data
- ratePlanIds (query, array<string>, opt) - The rate plan IDs used to filter the retrieved data
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group types used to filter the retrieved data
- unitGroupIds (query, array<string>, opt) - The unit group IDs used to filter the retrieved data
- timeSliceDefinitionIds (query, array<string>, opt) - The time slice definition IDs used to filter the retrieved data
- channelCodes (query, array<string>, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes used to filter the retrieved data
- sources (query, array<string>, opt) - The sources used to filter the retrieved data
- marketSegmentIds (query, array<string>, opt) - The market segment IDs used to filter the retrieved data
- travelPurpose (query, string, opt) enum: Business|Leisure - The travel purpose to filter the retrieved data
- expand (query, array<string>, opt) enum: businessDays - List of all embedded resources that should be expanded in the response. Possible values are: businessDays. All other values will be silently ignored.

## Responses
200 -> [PropertyPerformanceReportModel](../../schemas/reports/PropertyPerformanceReportModel.md)
- houseCount (integer(int32), req) - The number of units physically existing excluding the ones which are out of inventory
- houseItemsCount (integer(int32), req) - The number of items (e.g. beds, seats, etc.) physically existing excluding the ones which are out of inventory
- soldCount (integer(int32), req) - The number of sold units plus definitely blocked units from group bookings
- soldItemsCount (integer(int32), req) - The number of sold items (e.g. beds, seats, etc.) plus definitely blocked items from group bookings
- unsoldCount (integer(int32), req) - The number of unsold units: house count minus sold units and out of order units
- unsoldItemsCount (integer(int32), req) - The number of unsold items (e.g. beds, seats, etc.): house items count minus sold items and out of order items
- outOfOrderCount (integer(int32), req) - The number of units which are out of order
- outOfOrderItemsCount (integer(int32), req) - The number of items (e.g. beds, seats, etc.) which are out of order
- tentativelyBlockedCount (integer(int32), req) - The number of units which are tentatively blocked
- tentativelyBlockedItemsCount (integer(int32), req) - The number of items (beds, seats, etc.) which are tentatively blocked
- definitelyBlockedCount (integer(int32), req) - The number of units which are definitely blocked
- optionallyBlockedCount (integer(int32), req) - The number of units which are optionally blocked
- arrivalsCount (integer(int32), req) - The number of arrivals units
- departuresCount (integer(int32), req) - The number of departures units
- noShowsCount (integer(int32), req) - The number of no-show units
- cancellationsCount (integer(int32), req) - The number of cancelled units
- occupancyPercentage (number(double), req) - The occupancy in percent, which is the ratio of sold units in relation to house count minus out of order units
- grossUnitRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- netUnitRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- grossAccommodationRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- netAccommodationRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- grossFoodAndBeveragesRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- netFoodAndBeveragesRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- grossOtherRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- netOtherRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- grossAdr ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- netAdr ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- revPar ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- businessDays (array<[PropertyPerformanceReportItemModel](../../schemas/reports/PropertyPerformanceReportItemModel.md)>, null) - The breakdown by business day for the specified filter criteria
  - businessDay (string(date), req) - The business day
  - houseCount (integer(int32), req) - The number of units physically existing excluding the ones which are out of inventory
  - houseItemsCount (integer(int32), req) - The number of items (e.g. beds, seats, etc.) physically existing excluding the ones which are out of inventory
  - soldCount (integer(int32), req) - The number of sold units plus definitely blocked units from group bookings
  - soldItemsCount (integer(int32), req) - The number of sold items (e.g. beds, seats, etc.) plus definitely blocked items from group bookings
  - unsoldCount (integer(int32), req) - The number of unsold units: house count minus sold units and out of order units
  - unsoldItemsCount (integer(int32), req) - The number of unsold items (e.g. beds, seats, etc.): house items count minus sold items and out of order items
  - outOfOrderCount (integer(int32), req) - The number of units which are out of order
  - outOfOrderItemsCount (integer(int32), req) - The number of items (e.g. beds, seats, etc.) which are out of order
  - tentativelyBlockedCount (integer(int32), req) - The number of units which are tentatively blocked
  - tentativelyBlockedItemsCount (integer(int32), req) - The number of items (beds, seats, etc.) which are tentatively blocked
  - definitelyBlockedCount (integer(int32), req) - The number of definitely blocked units from group bookings
  - optionallyBlockedCount (integer(int32), req) - The number of optionally blocked units from group bookings
  - arrivalsCount (integer(int32), req) - The number of arrivals units
  - departuresCount (integer(int32), req) - The number of departures units
  - noShowsCount (integer(int32), req) - The number of no-show units
  - cancellationsCount (integer(int32), req) - The number of cancelled units
  - occupancyPercentage (number(double), req) - The occupancy in percent, which is the ratio of sold units in relation to house count minus out of order units
  - grossUnitRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - netUnitRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - grossAccommodationRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - netAccommodationRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - grossFoodAndBeveragesRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - netFoodAndBeveragesRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - grossOtherRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - netOtherRevenue ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - grossAdr ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - netAdr ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - revPar ([MonetaryValueModel](../../schemas/reports/MonetaryValueModel.md), req)
  - unitGroups (array<[PropertyPerformancePerUnitGroupModel](../../schemas/reports/PropertyPerformancePerUnitGroupModel.md)>, req) - The breakdown per unit group
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PropertyPerformanceReportModel](../../schemas/reports/PropertyPerformanceReportModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
