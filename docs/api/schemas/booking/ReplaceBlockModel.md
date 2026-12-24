# booking/ReplaceBlockModel
type: object | 1 op

## Fields
- from (string, req) - Start date and time from which the inventory will be blocked
- to (string, req) - End date and time until which the inventory will be blocked. Cannot be more than 5 years after the start date.
- grossDailyRate ([MonetaryValueModel](MonetaryValueModel.md), req)
- timeSlices (array<[CreateBlockTimeSliceModel](CreateBlockTimeSliceModel.md)>, req) - The list of time slices
- status (string, null) enum: Tentative|Definite|Canceled|Optional - The status to transition the block to as part of this edit. When omitted, the block keeps its current status and the amend is a plain update. 'Canceled' is not supported here; use the cancel action. Changing the status to Optional requires OptionalCutoff, IsOptionalDeductingInventory and OptionalCutoffBehavior.
- optionalCutoff (string, null) - The date and time by which a decision should be made on this optional block. Required when changing the block's status to Optional.
- isOptionalDeductingInventory (boolean, null) - Whether this optional block reduces availability like a definite block. Required when changing the block's status to Optional.
- optionalCutoffBehavior (string, null) enum: DoNothing|AutoRelease - What happens when the optional cutoff date is reached. Required when changing the block's status to Optional.

Example: {"from":"2026-11-22","grossDailyRate":{"amount":160,"currency":"EUR"},"timeSlices":[{"blockedUnits":3},{"blockedUnits":0},{"blockedUnits":7}],"to":"2026-11-25"}

Used by (request): [BookingBlock-actionsByIdAmendPut](../../ops/booking/BookingBlock-actionsByIdAmendPut.md)
