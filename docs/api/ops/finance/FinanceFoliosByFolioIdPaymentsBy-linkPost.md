# POST /finance/v1/folios/{folioId}/payments/by-link
FinanceFoliosByFolioIdPaymentsBy-linkPost | service: finance | tag: FolioPayments | kind: write
Summary: Creates a link to a payment form where guests can pay.
Creates a link to a payment form where guests can pay. To enable open invoice payment methods you need to provide at
least the paid charges with the request. For some open invoice payment methods you also need to ensure that the full
billing address of the folio is set, before you create the payment link. The payment will be processed asynchronously.
Use the location header to poll for the status of the payment. As long as a payment is pending it reduces the amount
of allowed payments for the folio.
Auth: oauth2, any of scopes: folios.manage, admin | fine-grained permission: core.folio_payments.create

## Parameters
- folioId (path, string, req)
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreatePaymentLinkRequest](../../schemas/finance/CreatePaymentLinkRequest.md)
- expiresAt (string(date-time), req) - The date that the link expires
- countryCode (string, req) [len 1..] - The payer's country code. Used to provide suitable for the payer payment methods and use default country language
- description (string, null) [len ..280] - Payment description. It will be shown on the payment form of the link
- payerEmail (string(email), null) - The email address of the payer or cardholder. It can be used to verify the identity of the payer and allow to catch a fraudulent usage of the payment account if the email address does not match the one on file at the bank
- returnUrl (string, null) [len ..8000, pattern ^https?:\/\/[^\s/$.?#].[^\s]*$] - Website URL used for redirection after payment is completed using the payment link.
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

Related: schemas: [CreatePaymentLinkRequest](../../schemas/finance/CreatePaymentLinkRequest.md), [PaymentCreatedModel](../../schemas/finance/PaymentCreatedModel.md) ; also used by: PaymentCreatedModel: [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md), [FinanceFoliosByFolioIdPaymentsBy-payment-accountPost](FinanceFoliosByFolioIdPaymentsBy-payment-accountPost.md), [FinanceFoliosByFolioIdPaymentsBy-terminalPost](FinanceFoliosByFolioIdPaymentsBy-terminalPost.md), [FinanceFoliosByFolioIdPaymentsPost](FinanceFoliosByFolioIdPaymentsPost.md) ; needs: folioId <- [FinanceFoliosGet](FinanceFoliosGet.md), [FinanceFoliosPost](FinanceFoliosPost.md) ; feeds: [FinanceFolio-actionsByFolioIdMove-paymentsPut](FinanceFolio-actionsByFolioIdMove-paymentsPut.md), [FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost](FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut](FinanceFoliosByFolioIdPaymentsByPaymentIdCancelPut.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdGet](FinanceFoliosByFolioIdPaymentsByPaymentIdGet.md), [FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost](FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost.md)
