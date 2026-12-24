# PUT /finance/v1/folio-actions/{folioId}/move-payments
FinanceFolio-actionsByFolioIdMove-paymentsPut | service: finance | tag: FolioActions | kind: write
Summary: Move multiple payments from one guest/booking folio to another.
Move payments from one guest/booking folio to another - moving between different bookings is not supported,
and will lead to an error. If one of the folios is closed, this action cannot be performed.
The PSP reference, if present, will be removed when moving and only be persisted on the original payment.
Auth: oauth2, any of scopes: charges.move, folios.manage, admin | fine-grained permission: core.folios.move_payment

## Parameters
- folioId (path, string, req) - The ID of the source folio from where the payments should be moved away.

## Request body (required): [MovePaymentsRequest](../../schemas/finance/MovePaymentsRequest.md)
- targetFolioId (string, req) - ID of the target folio
- reason (string, req) [len 1..] - Description of why the move is performed
- paymentIds (array<string>, req) - The IDs of the payments that should be moved

## Responses
204 Success.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [MovePaymentsRequest](../../schemas/finance/MovePaymentsRequest.md) ; needs: body.paymentIds <- [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md); folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
