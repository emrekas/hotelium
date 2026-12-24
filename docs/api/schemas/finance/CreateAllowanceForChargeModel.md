# finance/CreateAllowanceForChargeModel
type: object | 1 op

## Fields
- reason (string, req) [len 1..400] - Reason why this allowance is posted
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- businessDate (string(date), null) - The business date of the allowance. Defaults to the current date. In some cases you might want to post the allowances to the previous business date, this is only possible until 6 AM of the current day.

Example: {"amount":{"amount":1,"currency":"EUR"},"reason":"Reason"}

Used by (request): [FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost](../../ops/finance/FinanceFolio-actionsByFolioIdChargesByChargeIdAllowancesPost.md)
