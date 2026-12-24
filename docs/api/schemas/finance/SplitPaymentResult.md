# finance/SplitPaymentResult
type: object | 1 op

## Fields
- refundId (string, null)
- firstPaymentId (string, null)
- secondPaymentId (string, null)

Example: {"firstPaymentId":"ABCDEF-1-2","refundId":"ABCDEF-1-1","secondPaymentId":"ABCDEF-1-3"}

Used by (response): [FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost](../../ops/finance/FinanceFolio-actionsByFolioIdPaymentsByPaymentIdSplitPost.md)
