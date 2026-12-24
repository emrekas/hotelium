# PUT /finance/v1/folio-actions/{folioId}/move-all-charges
FinanceFolio-actionsByFolioIdMove-all-chargesPut | service: finance | tag: FolioActions | kind: write
Summary: Move all charges and transitory charges from one folio to another.
If one of the folios is closed, this action cannot be performed.
Only charges that can be moved will be moved.
Auth: oauth2, any of scopes: charges.move, folios.manage, admin | fine-grained permission: core.folios.move_charge

## Parameters
- folioId (path, string, req) - The ID of the source folio from where the charges should be moved away.

## Request body (required): [MoveAllChargesRequest](../../schemas/finance/MoveAllChargesRequest.md)
- targetFolioId (string, req) - ID of the target folio
- reason (string, req) [len 1..] - Description of why the move is performed

## Responses
204 Success.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [MoveAllChargesRequest](../../schemas/finance/MoveAllChargesRequest.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
