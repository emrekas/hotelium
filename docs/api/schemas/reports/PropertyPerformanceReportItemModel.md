# reports/PropertyPerformanceReportItemModel
type: object | 1 op

## Fields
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
- grossUnitRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- netUnitRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- grossAccommodationRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- netAccommodationRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- grossFoodAndBeveragesRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- netFoodAndBeveragesRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- grossOtherRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- netOtherRevenue ([MonetaryValueModel](MonetaryValueModel.md), req)
- grossAdr ([MonetaryValueModel](MonetaryValueModel.md), req)
- netAdr ([MonetaryValueModel](MonetaryValueModel.md), req)
- revPar ([MonetaryValueModel](MonetaryValueModel.md), req)
- unitGroups (array<[PropertyPerformancePerUnitGroupModel](PropertyPerformancePerUnitGroupModel.md)>, req) - The breakdown per unit group

Nested in: [PropertyPerformanceReportModel](PropertyPerformanceReportModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/PropertyPerformanceReportItemModel`
