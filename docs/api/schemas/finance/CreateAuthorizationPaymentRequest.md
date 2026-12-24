# finance/CreateAuthorizationPaymentRequest
type: object | 1 op

## Fields
- transactionReference (string, req) [len 1..] - Reference to the original authorization transaction
- referenceType (string) enum: PspReference|AuthorizationId - Type of TransactionReference used, default is PspReference When capturing a Consumption or Damage authorization, use AuthorizationId
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- paidCharges (array<[PaymentPaidChargesRequest](PaymentPaidChargesRequest.md)>, null) - List of charges and amount being covered by this payment.

Example: {"amount":{"amount":330,"currency":"EUR"},"paidCharges":[{"amount":230,"chargeId":"BLIPKWXP-1-1-1"}],"referenceType":"PspReference","transactionReference":"564578124534890J"}

Used by (request): [FinanceFoliosByFolioIdPaymentsBy-authorizationPost](../../ops/finance/FinanceFoliosByFolioIdPaymentsBy-authorizationPost.md)
