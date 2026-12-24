# PUT /booking/v1/block-actions/{id}/start-optional
BookingBlock-actionsByIdStart-optionalPut | service: booking | tag: BlockActions | kind: write
Summary: Convert an optional block to tentative when its booking window opens.
Internal callback the scheduler invokes when an 'Optional' block's start timer fires. It releases the
block ('Optional' to 'Tentative'). A stale fire - the block already left 'Optional', or its stored
start no longer matches the payload - is a no-op.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin

## Parameters
- id (path, string, req) - Id of the block that should be processed.

## Request body (required): [StartOptionalBlockModel](../../schemas/booking/StartOptionalBlockModel.md)
- expectedStartDateUtc (string(date-time), req) - The block start timestamp the scheduler fired for. It is compared against the block's stored start so a stale or replayed callback (the start was moved, or the block already left 'Optional') is ignored.

## Responses
204 The callback was applied, or was a no-op for a stale fire.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [StartOptionalBlockModel](../../schemas/booking/StartOptionalBlockModel.md) ; needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
