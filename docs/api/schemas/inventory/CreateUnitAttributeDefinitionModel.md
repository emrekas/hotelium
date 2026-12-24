# inventory/CreateUnitAttributeDefinitionModel
type: object | 1 op

## Fields
- name (string, req) [len 1..50] - The name of the unit attribute
- description (string, null) - The description of the unit attribute

Example: {"description":"Floor number","name":"Floor 1"}

Used by (request): [InventoryUnit-attributesPost](../../ops/inventory/InventoryUnit-attributesPost.md)
