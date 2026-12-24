# booking/SetBlockToOptionalModel
type: object | 1 op

## Fields
- optionalCutoff (string, req) - The date (or date and time) by which a decision must be made on this optional block. A bare date is interpreted as the end of that day in the property's time zone.
- isOptionalDeductingInventory (boolean, req) - Whether this optional block reduces availability like a definite block
- optionalCutoffBehavior (string, req) enum: DoNothing|AutoRelease - What happens when the optional cutoff date is reached

Used by (request): [BookingBlock-actionsByIdSet-to-optionalPut](../../ops/booking/BookingBlock-actionsByIdSet-to-optionalPut.md)
