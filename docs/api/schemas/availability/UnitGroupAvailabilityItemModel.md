# availability/UnitGroupAvailabilityItemModel
type: object | 1 op

## Fields
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- physicalCount (integer(int32), req) - The number of units physically existing on the property
- houseCount (integer(int32), req) - The number of units physically existing excluding the ones which are out of inventory
- soldCount (integer(int32), req) - The number of sold units including units picked up from blocks
- occupancy (number(double), req) - The percent value indicating the occupancy
- availableCount (integer(int32), req) - The number of units still available. This is the house count excluding the out of order units minus the already sold units.
- sellableCount (integer(int32), req) - The number of units available for selling already considering any defined overbooking limits. This number is the minimum of sellable units for the whole property (or house-level overbooking, if defined) and the sellable units of this unit group. If there are only 3 units sellable on the property, but 5 units sellable for this unit group, the sellable count will be 3. This situation can occur if another unit group or the whole house is overbooked.
- allowedOverbookingCount (integer(int32), req) - The number of units allowed for overbooking.
- maintenance ([MaintenanceModel](MaintenanceModel.md), req)
- block ([BlockUnitsModel](BlockUnitsModel.md), req)

Nested in: [UnitGroupAvailabilityTimeSliceItemModel](UnitGroupAvailabilityTimeSliceItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/UnitGroupAvailabilityItemModel`
