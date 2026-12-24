# finance/CorrectFolioRequest
type: object | 1 op

## Fields
- reason (string, req) [len 1..] - Description of why the correction is performed
- chargeIds (array<string>, null) - The IDs of the charges that should be moved
- allowanceIds (array<string>, null) - The IDs of the allowances that should be moved Only moving global allowances is supported
- transitoryChargeIds (array<string>, null) - The IDs of the transitory charges that should be moved

Example: {"allowanceIds":["IDDQD-1-A-1","IDDQD-1-A-5"],"chargeIds":["IDDQD-1-C-1","IDDQD-1-C-5"],"reason":"Minibar is not paid by the company","transitoryChargeIds":["IDDQD-1-TC-1","IDDQD-1-TC-5"]}

Used by (request): [FinanceFolio-actionsByFolioIdCorrectPost](../../ops/finance/FinanceFolio-actionsByFolioIdCorrectPost.md)
