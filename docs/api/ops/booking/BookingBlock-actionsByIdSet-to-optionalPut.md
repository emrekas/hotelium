# PUT /booking/v1/block-actions/{id}/set-to-optional
BookingBlock-actionsByIdSet-to-optionalPut | service: booking | tag: BlockActions | kind: write
Summary: Set a block to optional.
Set a specific block which is in status 'Tentative' to 'Optional'.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.set_to_optional

## Parameters
- id (path, string, req) - Id of the block that should be processed.

## Request body (required): [SetBlockToOptionalModel](../../schemas/booking/SetBlockToOptionalModel.md)
- optionalCutoff (string, req) - The date (or date and time) by which a decision must be made on this optional block. A bare date is interpreted as the end of that day in the property's time zone.
- isOptionalDeductingInventory (boolean, req) - Whether this optional block reduces availability like a definite block
- optionalCutoffBehavior (string, req) enum: DoNothing|AutoRelease - What happens when the optional cutoff date is reached

## Responses
204 Setting the block to optional was successful.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [SetBlockToOptionalModel](../../schemas/booking/SetBlockToOptionalModel.md) ; needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
