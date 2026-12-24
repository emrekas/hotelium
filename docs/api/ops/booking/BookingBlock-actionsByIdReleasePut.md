# PUT /booking/v1/block-actions/{id}/release
BookingBlock-actionsByIdReleasePut | service: booking | tag: BlockActions | kind: write
Summary: Release a block.
Release a specific block which is in status 'Definite'.
This changes the status to 'Tentative'.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.release

## Parameters
- id (path, string, req) - Id of the block that should be processed.

## Responses
204 Release of the block was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
