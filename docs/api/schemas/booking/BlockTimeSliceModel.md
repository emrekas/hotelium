# booking/BlockTimeSliceModel
type: object | 2 ops

## Fields
- from (string(date-time), req) - Start date and time from which units will be blocked
- to (string(date-time), req) - End date and time until which units will be blocked
- blockedUnits (integer(int32), req) - Number of units blocked for this time slice
- pickedUnits (integer(int32), req) - Number of units which have picked reservations for this time slice
- baseAmount ([AmountModel](AmountModel.md), req)
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [BlockItemModel](BlockItemModel.md), [BlockModel](BlockModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/BlockTimeSliceModel`
