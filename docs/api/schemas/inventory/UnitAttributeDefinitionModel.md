# inventory/UnitAttributeDefinitionModel
type: object | 2 ops

## Fields
- id (string, req) - The id of the unit attribute
- name (string, req) [len 1..] - The name of the unit attribute
- description (string, null) - The description of the unit attribute

Example: {"description":"Floor number","id":"KQOSXHLS","name":"Floor 1"}

Used by (response): [InventoryUnit-attributesByIdGet](../../ops/inventory/InventoryUnit-attributesByIdGet.md)
Nested in: [UnitAttributeDefinitionListModel](UnitAttributeDefinitionListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/UnitAttributeDefinitionModel`
