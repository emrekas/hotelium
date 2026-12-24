# PUT /booking/v1/block-actions/{id}/wash
BookingBlock-actionsByIdWashPut | service: booking | tag: BlockActions | kind: write
Summary: Wash a block.
Wash a specific block which is in status 'Definite'.
This releases all unpicked units.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.wash

## Parameters
- id (path, string, req) - Id of the block that should be processed.

## Responses
204 Wash of the block was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
