# PUT /booking/v1/block-actions/{id}/cancel
BookingBlock-actionsByIdCancelPut | service: booking | tag: BlockActions | kind: destructive
Summary: Cancel a block.
Cancel a specific block which is in status 'Definite' or 'Tentative'.
This changes the status to 'Canceled'.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.cancel

## Parameters
- id (path, string, req) - Id of the block that should be processed.

## Responses
204 Cancellation of the block was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
