# finance/BulkMoveRequest
type: object | 1 op

## Fields
- items (array<[BulkMoveItemRequest](BulkMoveItemRequest.md)>, req) - The list of actions to perform
- reason (string, req) [len 1..] - Description of why the move is performed

Example: {"items":[{"chargeIds":["SPRJDQNU-1-C-1","SPRJDQNU-1-C-5"],"sourceFolioId":"SPRJDQNU-1","targetFolioId":"KFCSQUID-1"},{"chargeIds":["TTDKOWNC-1-C-2","TTDKOWNC-1-C-3"],"sourceFolioId":"TTDKOWNC-1","targetFolioId":"YXPZMQAS-1"}],"reason":"Test"}

Used by (request): [FinanceFolio-actionsBulk-movePut](../../ops/finance/FinanceFolio-actionsBulk-movePut.md)
