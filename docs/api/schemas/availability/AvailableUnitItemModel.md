# availability/AvailableUnitItemModel
type: object | 2 ops

## Fields
- id (string, req) - The unit id
- name (string, req) [len 1..] - The name for the unit
- description (string, req) [len 1..] - The description for the unit
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md))
- status ([AvailableUnitItemStatusModel](AvailableUnitItemStatusModel.md), req)
- maxPersons (integer(int32), req) - Maximum number of persons for the unit
- attributes (array<[UnitAttributeModel](UnitAttributeModel.md)>, null) - Collection of user defined attributes of unit

Nested in: [AvailableUnitListModel](AvailableUnitListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses availability/AvailableUnitItemModel`
