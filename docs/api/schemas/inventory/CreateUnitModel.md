# inventory/CreateUnitModel
type: object | 2 ops

## Fields
- propertyId (string, req) - The id of the property where the unit will be created
- name (string, req) [len 1..] - The name for the unit
- description (map<string,string>, req) - The description for the unit
- unitGroupId (string, null) - The id of the unit group
- maxPersons (integer(int32), req) [range 1..] - Maximum number of persons for the unit
- condition (string, null) enum: Clean|CleanToBeInspected|Dirty - Condition of the unit
- attributes (array<[CreateUnitAttributeModel](CreateUnitAttributeModel.md)>, null) - Collection of user defined attributes of unit
- connectedUnits (array<[CreateConnectedUnitModel](CreateConnectedUnitModel.md)>, null) - The list of units this unit is composed of

Example: {"attributes":[],"condition":"Clean","connectedUnits":[{"unitId":"MUC-MTA"},{"unitId":"MUC-JQI"}],"description":{"de":"Suite Zimmer","en":"Suite room"},"maxPersons":3,"name":"S.102","propertyId":"MUC","unitGroupId":"MUC-SUI"}

Used by (request): [InventoryUnitsPost](../../ops/inventory/InventoryUnitsPost.md)
Nested in: [BulkCreateUnitsModel](BulkCreateUnitsModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses inventory/CreateUnitModel`
