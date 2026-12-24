# availability/BlockUnitsModel
type: object | 1 op

## Fields
- definite (integer(int32), req) - The number of units which are definitely blocked
- tentative (integer(int32), req) - The number of units which are tentatively blocked
- optional (integer(int32), req) - The number of units which are optionally blocked
- optionalDeducting (integer(int32), req) - The number of units which are optionally blocked and reduce availability
- picked (integer(int32), req) - The number of units which are picked from blocked
- remaining (integer(int32), req) - The number of units which are not yet picked

Nested in: [PropertyAvailabilityModel](PropertyAvailabilityModel.md), [UnitGroupAvailabilityItemModel](UnitGroupAvailabilityItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/BlockUnitsModel`
