# finance/AddedChargeModel
type: object | 3 ops

## Fields
- id (string, req) - The id of the added charge
- feeChargeIds (array<string>, null) - The fee charges ids

Example: {"feeChargeIds":["XT347518-1-SERVICE-1"],"id":"XT347518-1-1"}

Used by (response): [FinanceFolio-actionsByFolioIdCancellation-feePost](../../ops/finance/FinanceFolio-actionsByFolioIdCancellation-feePost.md), [FinanceFolio-actionsByFolioIdChargesPost](../../ops/finance/FinanceFolio-actionsByFolioIdChargesPost.md), [FinanceFolio-actionsByFolioIdNo-show-feePost](../../ops/finance/FinanceFolio-actionsByFolioIdNo-show-feePost.md)
