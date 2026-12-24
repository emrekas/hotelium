# finance/CreatePaymentRefundRequest
type: object | 1 op

## Fields
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- businessDate (string(date), null) - The business date of the refund. Defaults to the current date. In some cases you might want to post the refunds to the previous business date, this is only possible until 6 AM of the current day.
- reason (string, null) - The reason for payment refund

Example: {"amount":{"amount":10,"currency":"EUR"},"businessDate":"2026-11-17","reason":"Refund for the cancelled service"}

Used by (request): [FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost](../../ops/finance/FinanceFoliosByFolioIdPaymentsByPaymentIdRefundsPost.md)
