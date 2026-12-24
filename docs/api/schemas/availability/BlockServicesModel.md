# availability/BlockServicesModel
type: object | 1 op

## Fields
- definite (integer(int32), req) - The number of services which are definitely blocked
- tentative (integer(int32), req) - The number of services which are tentatively blocked
- optional (integer(int32), req) - The number of services which are optionally blocked
- optionalDeducting (integer(int32), req) - The number of services which are optionally blocked and reduce availability
- picked (integer(int32), req) - The number of services which are picked from blocked
- remaining (integer(int32), req) - The number of services which are not yet picked

Nested in: [ServiceAvailabilityItemModel](ServiceAvailabilityItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/BlockServicesModel`
