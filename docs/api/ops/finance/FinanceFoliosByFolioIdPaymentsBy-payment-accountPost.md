# POST /finance/v1/folios/{folioId}/payments/by-payment-account
FinanceFoliosByFolioIdPaymentsBy-payment-accountPost | service: finance | tag: FolioPayments | kind: write
Summary: Trigger a payment using the payment account stored on the reservation or booking.
Trigger a payment for the folio using the payment account stored on the reservation or booking. The payment will be processed asynchronously. Use the location header
to poll for the status of the payment. As long as a payment is pending it reduces the amount of allowed payments for the folio. The payment times out after 60 minutes
automatically
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folio_payments.create

## Parameters
- folioId (path, string, req)
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAccountPaymentRequest](../../schemas/finance/CreateAccountPaymentRequest.md)
- accountOwner (string, null) enum: Guest|Booker - Account owner of the payment account, default is `Guest`. Will be ignored if PaymentAccountId is provided - DEPRECATED: AccountOwner is deprecated, use PaymentAccountId instead. This field will be removed on May 15, 2026. From this date onwards, PaymentAccountId will be a required parameter.
- paymentAccountId (string, null) - Optional payment account id. If passed, it is verified that the provided payment account is available for the folio. From Feb 15, 2026 onwards, PaymentAccountId will be a required parameter.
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

Related: schemas: [CreateAccountPaymentRequest](../../schemas/finance/CreateAccountPaymentRequest.md), [PaymentCreatedModel](../../schemas/finance/PaymentCreatedModel.md) ; also used by: PaymentCreatedModel: [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-linkPost](FinanceFoliosByFolioIdPaymentsBy-linkPost.md), [FinanceFoliosByFolioIdPaymentsBy-terminalPost](FinanceFoliosByFolioIdPaymentsBy-terminalPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md)
