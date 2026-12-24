# finance/BulkAllowanceCreatedModel
type: object | 1 op

## Fields
- items (array<[BulkAllowanceCreatedItemModel](BulkAllowanceCreatedItemModel.md)>, req) - Allowances that have been created

Example: {"items":[{"id":"IDFKA-1-1-A-1","sourceChargeId":"IDKFA-1-1-TS-1"},{"id":"IDFKA-1-1-A-2","sourceChargeId":"IDKFA-1-1-ES-2"}]}

Used by (response): [FinanceFolio-actionsByFolioIdBulk-allowancesPost](../../ops/finance/FinanceFolio-actionsByFolioIdBulk-allowancesPost.md)
