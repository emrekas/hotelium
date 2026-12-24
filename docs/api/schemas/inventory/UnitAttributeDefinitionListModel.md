# inventory/UnitAttributeDefinitionListModel
type: object | 1 op

## Fields
- unitAttributes (array<[UnitAttributeDefinitionModel](UnitAttributeDefinitionModel.md)>, req) - List of unit attributes
- count (integer(int64), req) - Total count of items

Example: {"count":2,"unitAttributes":[{"description":"Floor number","id":"KQOSXHLS","name":"Floor 1"},{"description":"View from the room","id":"ADVFSSUL","name":"Street view"}]}

Used by (response): [InventoryUnit-attributesGet](../../ops/inventory/InventoryUnit-attributesGet.md)
