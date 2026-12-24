# availability/AvailableUnitListModel
type: object | 2 ops

## Fields
- units (array<[AvailableUnitItemModel](AvailableUnitItemModel.md)>, req) - List of units
- count (integer(int64), req) - Total count of items

Used by (response): [AvailabilityReservationsByIdUnitsGet](../../ops/availability/AvailabilityReservationsByIdUnitsGet.md), [AvailabilityUnitsGet](../../ops/availability/AvailabilityUnitsGet.md)
