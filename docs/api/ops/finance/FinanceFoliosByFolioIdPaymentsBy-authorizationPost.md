# POST /finance/v1/folios/{folioId}/payments/by-authorization
FinanceFoliosByFolioIdPaymentsBy-authorizationPost | service: finance | tag: FolioPayments | kind: write
Summary: Captures a specific amount from a pre-authorization and posts it to the folio.
Captures a specific amount from a pre-authorization and posts it to the folio. For the pre-authorization please ensure to set the respective metadata in the original payment
transaction. The flow type has to be set to CaptureOnly. For more information please refer to the documentation of how to do a pre-authorization on a booking engine.
The payment will be processed asynchronously. Use the location header to poll for the status of the payment. As long as a payment is pending it reduces the amount of allowed
payments for the folio. The payment times out after 60 minutes automatically
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folio_payments.create

## Parameters
- folioId (path, string, req)
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAuthorizationPaymentRequest](../../schemas/finance/CreateAuthorizationPaymentRequest.md)
- transactionReference (string, req) [len 1..] - Reference to the original authorization transaction
- referenceType (string) enum: PspReference|AuthorizationId - Type of TransactionReference used, default is PspReference When capturing a Consumption or Damage authorization, use AuthorizationId
- amount ([MonetaryValueModel](../../schemas/finance/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- paidCharges (array<[PaymentPaidChargesRequest](../../schemas/finance/PaymentPaidChargesRequest.md)>, null) - List of charges and amount being covered by this payment.
  - chargeId (string, req) - The ID of the charge being paid
  - amount (number(double), req) - The amount being covered with the payment. If not provided it is assumed that the payment is covering the full amount of the charge

## Responses
201 Payment was created and will be processed. -> [PaymentCreatedModel](../../schemas/finance/PaymentCreatedModel.md) [headers: Location]
- id (string, req)

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateAuthorizationPaymentRequest](../../schemas/finance/CreateAuthorizationPaymentRequest.md), [PaymentCreatedModel](../../schemas/finance/PaymentCreatedModel.md) ; also used by: PaymentCreatedModel: [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsBy-payment-accountPost](FinanceFoliosByFolioIdPaymentsBy-payment-accountPost.md), [FinanceFoliosByFolioIdPaymentsBy-terminalPost](FinanceFoliosByFolioIdPaymentsBy-terminalPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md) ; feeds: [FinanceFolio-actionsByFolioIdMove-paymentsPut](FinanceFolio-actionsByFolioIdMove-paymentsPut.md), [FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost](FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut](FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdGet](FinanceFoliosByFolioIdPaymentsByPaymentIdGet.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost](FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost.md)
