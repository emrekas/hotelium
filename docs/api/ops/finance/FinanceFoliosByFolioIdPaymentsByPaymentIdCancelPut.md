# PUT /finance/v1/folios/{folioId}/payments/{paymentId}/cancel
FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut | service: finance | tag: FolioPayments | kind: destructive
Summary: Cancels a pending payment link.
Sets a pending payment with payment link to cancelled and triggers the cancellation.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folio_payments.cancel

## Parameters
- folioId (path, string, req)
- paymentId (path, string, req) - The id of the payment.

## Responses
204 Success

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md); paymentId <- [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md)
