# finance/CreatePaymentLinkRequest
type: object | 1 op

## Fields
- expiresAt (string(date-time), req) - The date that the link expires
- countryCode (string, req) [len 1..] - The payer's country code. Used to provide suitable for the payer payment methods and use default country language
- description (string, null) [len ..280] - Payment description. It will be shown on the payment form of the link
- payerEmail (string(email), null) - The email address of the payer or cardholder. It can be used to verify the identity of the payer and allow to catch a fraudulent usage of the payment account if the email address does not match the one on file at the bank
- returnUrl (string, null) [len ..8000, pattern ^https?:\/\/[^\s/$.?#].[^\s]*$] - Website URL used for redirection after payment is completed using the payment link.
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- paidCharges (array<[PaymentPaidChargesRequest](PaymentPaidChargesRequest.md)>, null) - List of charges and amount being covered by this payment.

Example: {"amount":{"amount":150,"currency":"EUR"},"countryCode":"de","description":"Prepayment for the group booking apaleo Summer party","expiresAt":"2026-11-19T11:46:52.22024Z","paidCharges":[{"amount":230,"chargeId":"BLIPKWXP-1-1-1"}],"payerEmail":"0chai@hemenal5.space","returnUrl":"https://example.com/return"}

Used by (request): [FinanceFoliosByFolioIdPaymentsBy-linkPost](../../ops/finance/FinanceFoliosByFolioIdPaymentsBy-linkPost.md)
