# availability/HouseOverbookingListModel
type: object | 1 op

## Fields
- timeSlices (array<[HouseOverbookingTimeSliceModel](HouseOverbookingTimeSliceModel.md)>, req) - A list of time slices where house-level overbooking is applied
- count (integer(int64), req) - Total count of items

Example: {"count":2,"timeSlices":[{"from":"2025-01-01T00:00:00Z","houseOverbookingLimit":5,"to":"2025-01-02T00:00:00Z"},{"from":"2025-01-04T00:00:00Z","houseOverbookingLimit":5,"to":"2025-01-05T00:00:00Z"}]}

Used by (response): [AvailabilityPropertiesByIdGet](../../ops/availability/AvailabilityPropertiesByIdGet.md)
