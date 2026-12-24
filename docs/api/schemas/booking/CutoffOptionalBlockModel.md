# booking/CutoffOptionalBlockModel
type: object | 1 op

## Fields
- expectedOptionalCutoffUtc (string(date-time), req) - The optional cutoff timestamp the scheduler fired for. It is compared against the block's stored optional cutoff so a stale or replayed callback (the cutoff was moved, or the block already left 'Optional') is ignored.

Used by (request): [BookingBlock-actionsByIdCutoff-optionalPut](../../ops/booking/BookingBlock-actionsByIdCutoff-optionalPut.md)
