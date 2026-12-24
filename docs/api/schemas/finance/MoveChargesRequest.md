# finance/MoveChargesRequest
type: object | 1 op

## Fields
- targetFolioId (string, req) - ID of the target folio
- reason (string, req) [len 1..] - Description of why the move is performed
- chargeIds (array<string>, null) - The IDs of the charges that should be moved
- allowanceIds (array<string>, null) - The IDs of the allowances that should be moved. Only moving global allowances is supported
- transitoryChargeIds (array<string>, null) - The IDs of the transitory charges that should be moved

Example: {"allowanceIds":["KFCSQUID-1-A-1","KFCSQUID-1-A-2"],"chargeIds":["KFCSQUID-1-C-1","KFCSQUID-1-C-5"],"reason":"Test","targetFolioId":"KFCSQUID-1","transitoryChargeIds":["KFCSQUID-1-TC-1","KFCSQUID-1-TC-2"]}

Used by (request): [FinanceFolio-actionsByFolioIdMove-chargesPut](../../ops/finance/FinanceFolio-actionsByFolioIdMove-chargesPut.md)
