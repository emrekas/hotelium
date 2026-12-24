# HEAD /booking/v1/blocks/{id}
BookingBlocksByIdHead | service: booking | tag: Block | kind: read
Summary: Check if a block exists
Check if a block exists by id
Auth: oauth2, any of scopes: blocks.read, reservations.read, reservations.manage, admin | fine-grained permission: core.blocks.read

## Parameters
- id (path, string, req) - The id of the block.

## Responses
200 The block exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
