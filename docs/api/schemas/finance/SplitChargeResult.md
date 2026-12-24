# finance/SplitChargeResult
type: object | 1 op

## Fields
- allowanceId (string, req)
- firstChargeId (string, req)
- secondChargeId (string, req)

Example: {"allowanceId":"ABCDEF-1-1","firstChargeId":"ABCDEF-1-2","secondChargeId":"ABCDEF-1-2"}

Used by (response): [FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost](../../ops/finance/FinanceFolio-actionsByFolioIdChargesByChargeIdSplitPost.md)
