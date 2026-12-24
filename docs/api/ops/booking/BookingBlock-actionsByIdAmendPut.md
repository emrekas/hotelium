# PUT /booking/v1/block-actions/{id}/amend
BookingBlock-actionsByIdAmendPut | service: booking | tag: BlockActions | kind: write
Summary: Allow to modify a block
Use this call to modify a block.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.amend

## Parameters
- id (path, string, req) - Id of the block to be modified.

## Request body (required): [ReplaceBlockModel](../../schemas/booking/ReplaceBlockModel.md)
- from (string, req) - Start date and time from which the inventory will be blocked
- to (string, req) - End date and time until which the inventory will be blocked. Cannot be more than 5 years after the start date.
- grossDailyRate ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- timeSlices (array<[CreateBlockTimeSliceModel](../../schemas/booking/CreateBlockTimeSliceModel.md)>, req) - The list of time slices
  - blockedUnits (integer(int32), req) - Number of units blocked for the time slice
- status (string, null) enum: Tentative|Definite|Canceled|Optional - The status to transition the block to as part of this edit. When omitted, the block keeps its current status and the amend is a plain update. 'Canceled' is not supported here; use the cancel action. Changing the status to Optional requires OptionalCutoff, IsOptionalDeductingInventory and OptionalCutoffBehavior.
- optionalCutoff (string, null) - The date and time by which a decision should be made on this optional block. Required when changing the block's status to Optional.
- isOptionalDeductingInventory (boolean, null) - Whether this optional block reduces availability like a definite block. Required when changing the block's status to Optional.
- optionalCutoffBehavior (string, null) enum: DoNothing|AutoRelease - What happens when the optional cutoff date is reached. Required when changing the block's status to Optional.

## Responses
204 Replace of the block was successful.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceBlockModel](../../schemas/booking/ReplaceBlockModel.md) ; needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
