# booking/TimeSliceListModel
type: object | 1 op

## Fields
- timeSlices (array<[TimeSliceItemModel](TimeSliceItemModel.md)>, null) - List of time slices
- count (integer(int64), req) - Total count of items

Used by (response): [BookingOffer-indexGet](../../ops/booking/BookingOffer-indexGet.md)
