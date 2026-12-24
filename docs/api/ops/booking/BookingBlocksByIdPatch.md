# PATCH /booking/v1/blocks/{id}
BookingBlocksByIdPatch | service: booking | tag: Block | kind: write
Summary: Allows to modify certain block properties
Here is the list of operations that are currently allowed:
- Add, replace and remove MarketSegment
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin | fine-grained permission: core.blocks.modify

## Parameters
- id (path, string, req) - Id of the block to be modified.

## Request body (required): array<[Operation](../../schemas/booking/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/booking/Operation.md) ; also used by: Operation: [BookingBookingsByIdPatch](BookingBookingsByIdPatch.md), [BookingGroupsByIdPatch](BookingGroupsByIdPatch.md), [BookingReservationsByIdPatch](BookingReservationsByIdPatch.md) ; needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
