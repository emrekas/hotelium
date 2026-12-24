# booking/TimeSliceItemModel
type: object | 1 op

## Fields
- from (string(date-time), req) - Date and time the time slice begins
- to (string(date-time), req) - Date and time the time slice ends
- offers (array<[TimeSliceOfferItemModel](TimeSliceOfferItemModel.md)>, null) - List of offers for this time slice

Nested in: [TimeSliceListModel](TimeSliceListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/TimeSliceItemModel`
