# finance/MovePaymentsRequest
type: object | 1 op

## Fields
- targetFolioId (string, req) - ID of the target folio
- reason (string, req) [len 1..] - Description of why the move is performed
- paymentIds (array<string>, req) - The IDs of the payments that should be moved

Example: {"paymentIds":["KFCSQUID-1-C-1","KFCSQUID-1-C-5"],"reason":"Test","targetFolioId":"KFCSQUID-1"}

Used by (request): [FinanceFolio-actionsByFolioIdMove-paymentsPut](../../ops/finance/FinanceFolio-actionsByFolioIdMove-paymentsPut.md)
