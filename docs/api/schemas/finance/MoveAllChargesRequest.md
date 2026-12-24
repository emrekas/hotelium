# finance/MoveAllChargesRequest
type: object | 1 op

## Fields
- targetFolioId (string, req) - ID of the target folio
- reason (string, req) [len 1..] - Description of why the move is performed

Example: {"reason":"Test","targetFolioId":"KFCSQUID-1"}

Used by (request): [FinanceFolio-actionsByFolioIdMove-all-chargesPut](../../ops/finance/FinanceFolio-actionsByFolioIdMove-all-chargesPut.md)
