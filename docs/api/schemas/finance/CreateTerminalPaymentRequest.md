# finance/CreateTerminalPaymentRequest
type: object | 1 op

## Fields
- terminalId (string, req) [len 1..] - Terminal to be used for the payment
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- paidCharges (array<[PaymentPaidChargesRequest](PaymentPaidChargesRequest.md)>, null) - List of charges and amount being covered by this payment.

Example: {"amount":{"amount":230,"currency":"EUR"},"paidCharges":[{"amount":230,"chargeId":"BLIPKWXP-1-1-1"}],"terminalId":"V400m-324689704"}

Used by (request): [FinanceFoliosByFolioIdPaymentsBy-terminalPost](../../ops/finance/FinanceFoliosByFolioIdPaymentsBy-terminalPost.md)
