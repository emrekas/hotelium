# booking/StartOptionalBlockModel
type: object | 1 op

## Fields
- expectedStartDateUtc (string(date-time), req) - The block start timestamp the scheduler fired for. It is compared against the block's stored start so a stale or replayed callback (the start was moved, or the block already left 'Optional') is ignored.

Used by (request): [BookingBlock-actionsByIdStart-optionalPut](../../ops/booking/BookingBlock-actionsByIdStart-optionalPut.md)
