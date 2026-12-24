# finance/SplitPaymentRequest
type: object | 1 op

## Fields
- percent (number(double), null) - The percent to split payment (between 0 and 100)
- amount ([MonetaryValueModel](MonetaryValueModel.md))
- type (string, req) enum: ByPercent|ByAmount - How to split the payment: by percent value, or by absolute amount

Example: {"percent":51,"type":"ByPercent"}

Used by (request): [FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost](../../ops/finance/FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost.md)
