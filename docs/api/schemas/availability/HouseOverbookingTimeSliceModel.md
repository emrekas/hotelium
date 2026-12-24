# availability/HouseOverbookingTimeSliceModel
type: object | 1 op

## Fields
- from (string(date-time), req) - The time the slice starts.
- to (string(date-time), req) - The time the slice ends.
- houseOverbookingLimit (integer(int32), req) - The overbooking limit applied.

Nested in: [HouseOverbookingListModel](HouseOverbookingListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses availability/HouseOverbookingTimeSliceModel`
