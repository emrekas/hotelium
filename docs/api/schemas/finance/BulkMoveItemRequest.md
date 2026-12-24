# finance/BulkMoveItemRequest
type: object | 1 op

## Fields
- sourceFolioId (string, req) - ID of the source folio
- targetFolioId (string, req) - ID of the target folio
- chargeIds (array<string>, null) - The IDs of the charges that should be moved

Nested in: [BulkMoveRequest](BulkMoveRequest.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/BulkMoveItemRequest`
