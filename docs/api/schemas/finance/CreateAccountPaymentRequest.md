# finance/CreateAccountPaymentRequest
type: object | 1 op

## Fields
- accountOwner (string, null) enum: Guest|Booker - Account owner of the payment account, default is `Guest`. Will be ignored if PaymentAccountId is provided - DEPRECATED: AccountOwner is deprecated, use PaymentAccountId instead. This field will be removed on May 15, 2026. From this date onwards, PaymentAccountId will be a required parameter.
- paymentAccountId (string, null) - Optional payment account id. If passed, it is verified that the provided payment account is available for the folio. From Feb 15, 2026 onwards, PaymentAccountId will be a required parameter.
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- paidCharges (array<[PaymentPaidChargesRequest](PaymentPaidChargesRequest.md)>, null) - List of charges and amount being covered by this payment.

Example: {"amount":{"amount":230,"currency":"EUR"},"paidCharges":[{"amount":200,"chargeId":"BLIPKWXP-1-1-1"}],"paymentAccountId":"UBMFXUFH"}

Used by (request): [FinanceFoliosByFolioIdPaymentsBy-payment-accountPost](../../ops/finance/FinanceFoliosByFolioIdPaymentsBy-payment-accountPost.md)
