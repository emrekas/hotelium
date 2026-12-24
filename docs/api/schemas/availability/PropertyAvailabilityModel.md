# availability/PropertyAvailabilityModel
type: object | 1 op

## Fields
- physicalCount (integer(int32), req) - The number of units physically existing on the property
- houseCount (integer(int32), req) - The number of units physically existing excluding the ones which are out of inventory
- soldCount (integer(int32), req) - The number of sold units including units picked up from blocks
- occupancy (number(double), req) - The percent value indicating the occupancy
- sellableCount (integer(int32), req) - The number of units available for selling. This is the house count excluding the out of order and the already sold units. Any defined overbooking limits are also already considered
- allowedOverbookingCount (integer(int32), req) - The number of units which are allowed for overbooking
- houseOverbookingLimit (integer(int32), null) - The overbooking limit set on the property level.
- maintenance ([MaintenanceModel](MaintenanceModel.md), req)
- block ([BlockUnitsModel](BlockUnitsModel.md), req)

Nested in: [UnitGroupAvailabilityTimeSliceItemModel](UnitGroupAvailabilityTimeSliceItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/PropertyAvailabilityModel`
