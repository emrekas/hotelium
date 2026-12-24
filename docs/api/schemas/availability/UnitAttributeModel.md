# availability/UnitAttributeModel
type: object | 2 ops

## Fields
- id (string, req) - Id of unit attribute
- name (string, req) [len 1..] - The name of the unit attribute
- description (string, null) - Description of unit attribute

Nested in: [AvailableUnitItemModel](AvailableUnitItemModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses availability/UnitAttributeModel`
