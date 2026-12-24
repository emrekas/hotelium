# PUT /finance/v1/folio-actions/bulk-move
FinanceFolio-actionsBulk-movePut | service: finance | tag: FolioActions | kind: write
Summary: Move multiple charges from one folio to another. Multiple source folios and multiple target folios can be specified.
If one of the folios is closed, this action cannot be performed.
If any of the specified charges does not exist, this action cannot be performed.
Moving negative charges to a house folio is not supported. Create additional folios instead, and move the charges there.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folios.move_charge

## Request body (required): [BulkMoveRequest](../../schemas/finance/BulkMoveRequest.md)
- items (array<[BulkMoveItemRequest](../../schemas/finance/BulkMoveItemRequest.md)>, req) - The list of actions to perform
  - sourceFolioId (string, req) - ID of the source folio
  - targetFolioId (string, req) - ID of the target folio
  - chargeIds (array<string>, null) - The IDs of the charges that should be moved
- reason (string, req) [len 1..] - Description of why the move is performed

## Responses
204 Success.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [BulkMoveRequest](../../schemas/finance/BulkMoveRequest.md)
