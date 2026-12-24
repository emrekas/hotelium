# PUT /finance/v1/folio-actions/{folioId}/move-charges
FinanceFolio-actionsByFolioIdMove-chargesPut | service: finance | tag: FolioActions | kind: write
Summary: Move multiple charges, allowances and transitory charges from one folio to another.
If one of the folios is closed, this action cannot be performed.
If any of the specified charges does not exist, this action cannot be performed.
Moving negative charges to a house folio is not supported. Create additional folios instead, and move the charges there.
Auth: oauth2, any of scopes: charges.move, folios.manage, admin | fine-grained permission: core.folios.move_charge

## Parameters
- folioId (path, string, req) - The ID of the source folio from where the charges should be moved away.

## Request body (required): [MoveChargesRequest](../../schemas/finance/MoveChargesRequest.md)
- targetFolioId (string, req) - ID of the target folio
- reason (string, req) [len 1..] - Description of why the move is performed
- chargeIds (array<string>, null) - The IDs of the charges that should be moved
- allowanceIds (array<string>, null) - The IDs of the allowances that should be moved. Only moving global allowances is supported
- transitoryChargeIds (array<string>, null) - The IDs of the transitory charges that should be moved

## Responses
204 Success.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [MoveChargesRequest](../../schemas/finance/MoveChargesRequest.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
