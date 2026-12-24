# POST /finance/v1/folio-actions/{folioId}/payments/{paymentId}/split
FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost | service: finance | tag: FolioActions | kind: write
Summary: Splits a payment into two using the percent or amount provided Creates a refund and two new payments.
Auth: oauth2, any of scopes: payments.create, refunds.create, folios.manage, admin | fine-grained permission: core.folios.split_payment

## Parameters
- folioId (path, string, req) - The folio ID
- paymentId (path, string, req) - The ID of the payment
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [SplitPaymentRequest](../../schemas/finance/SplitPaymentRequest.md)
- percent (number(double), null) - The percent to split payment (between 0 and 100)
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md))
  - amount (number(double), req)
  - currency (string, req)
- type (string, req) enum: ByPercent|ByAmount - How to split the payment: by percent value, or by absolute amount

## Responses
200 OK -> [SplitPaymentResult](../../schemas/finance/SplitPaymentResult.md)
- refundId (string, null)
- firstPaymentId (string, null)
- secondPaymentId (string, null)
204 No Content

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [SplitPaymentRequest](../../schemas/finance/SplitPaymentRequest.md), [SplitPaymentResult](../../schemas/finance/SplitPaymentResult.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md); paymentId <- [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md)
