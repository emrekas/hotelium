# PUT /booking/v1/block-actions/{id}/confirm
BookingBlock-actionsByIdConfirmPut | service: booking | tag: BlockActions | kind: write
Summary: Confirm a block.
Confirm a specific block which is in status 'Tentative'.
This changes the status to 'Definite'.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.confirm

## Parameters
- id (path, string, req) - Id of the block that should be processed.

## Responses
204 Confirmation of the block was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
