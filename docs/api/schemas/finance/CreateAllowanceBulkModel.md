# finance/CreateAllowanceBulkModel
type: object | 1 op

## Fields
- items (array<[CreateAllowanceBulkItemModel](CreateAllowanceBulkItemModel.md)>, req) - The list of actions to perform
- reason (string, req) [len 1..400] - Description of why allowances are added
- businessDate (string(date), null) - The business date of the allowance. Defaults to the current date. In some cases you might want to post the allowances to the previous business date, this is only possible until 6 AM of the current day.

Example: {"items":[{"amount":{"amount":13,"currency":"EUR"},"chargeId":"IDDQD-1-1-TS-1"},{"amount":{"amount":37,"currency":"EUR"},"chargeId":"IDDQD-1-1-ES-2"}],"reason":"discount"}

Used by (request): [FinanceFolio-actionsByFolioIdBulk-allowancesPost](../../ops/finance/FinanceFolio-actionsByFolioIdBulk-allowancesPost.md)
