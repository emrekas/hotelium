# DELETE /booking/v1/blocks/{id}
BookingBlocksByIdDelete | service: booking | tag: Block | kind: destructive
Summary: Delete a specific block
Use this call to delete a block. This is only possible as long as no reservation was picked up yet even if all of
them are canceled
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.delete

## Parameters
- id (path, string, req) - The id of the block.

## Responses
204 Deletion of the block was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
