# POST /finance/v1/folios/{folioId}/payments/{paymentId}/refunds
FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost | service: finance | tag: FolioPayments | kind: write
Summary: Trigger a refund for a specific payment.
Trigger a refund for a specific payment on this folio. The refund will be processed asynchronously. Use the location header to poll for
the status of the refund. As long as a refund is pending the allowed refund amount for this payment will be reduced by the amount. The refund
times out after 10 minutes automatically
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folio_refunds.create

## Parameters
- folioId (path, string, req)
- paymentId (path, string, req) - The payment Id.
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreatePaymentRefundRequest](../../schemas/finance/CreatePaymentRefundRequest.md)
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- businessDate (string(date), null) - The business date of the refund. Defaults to the current date. In some cases you might want to post the refunds to the previous business date, this is only possible until 6 AM of the current day.
- reason (string, null) - The reason for payment refund

## Responses
201 Refund was created and will be processed. -> [RefundCreatedModel](../../schemas/finance/RefundCreatedModel.md) [headers: Location]
- id (string, req)

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreatePaymentRefundRequest](../../schemas/finance/CreatePaymentRefundRequest.md), [RefundCreatedModel](../../schemas/finance/RefundCreatedModel.md) ; also used by: RefundCreatedModel: [FinanceFoliosByFolioIdRefundsPost](FinanceFoliosByFolioIdRefundsPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md); paymentId <- [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md) ; feeds: [FinanceFoliosByFolioIdRefundsByRefundIdGet](FinanceFoliosByFolioIdRefundsByRefundIdGet.md)
