# PUT /booking/v1/block-actions/{id}/cutoff-optional
BookingBlock-actionsByIdCutoff-optionalPut | service: booking | tag: BlockActions | kind: write
Summary: Apply the optional cutoff behavior for a block whose cutoff has been reached.
Internal callback the scheduler invokes when an 'Optional' block's cutoff timer fires. Depending on
the block's stored cutoff behavior, this either releases the block ('Optional' to 'Tentative') or
leaves it untouched. A stale fire - the block already left 'Optional', or its stored cutoff no longer
matches the payload - is a no-op.
Auth: oauth2, any of scopes: blocks.manage, reservations.manage, admin

## Parameters
- id (path, string, req) - Id of the block that should be processed.

## Request body (required): [CutoffOptionalBlockModel](../../schemas/booking/CutoffOptionalBlockModel.md)
- expectedOptionalCutoffUtc (string(date-time), req) - The optional cutoff timestamp the scheduler fired for. It is compared against the block's stored optional cutoff so a stale or replayed callback (the cutoff was moved, or the block already left 'Optional') is ignored.

## Responses
204 The callback was applied, or was a no-op for a stale fire.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CutoffOptionalBlockModel](../../schemas/booking/CutoffOptionalBlockModel.md) ; needs: id <- [BookingBlocksGet](BookingBlocksGet.md), [BookingBlocksPost](BookingBlocksPost.md)
