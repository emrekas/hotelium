# inventory/ReplaceUnitGroupModel
type: object | 1 op

## Fields
- name (map<string,string>, req) - The name for the unit group
- description (map<string,string>, req) - The description for the unit group
- maxPersons (integer(int32)) - Maximum number of persons for the unit group. If this value is increased, the surcharges for the related rate plans must be specified in order for the rate plans to be sellable for the new possible occupancies.
- rank (integer(int32), null) [range 1..] - The unit group rank Restrictions: - Should be greater or equal to one
- connectedUnitGroups (array<[ReplaceConnectedUnitGroupModel](ReplaceConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of

Example: {"description":{"de":"Dies ist ein schönes Zimmer mit Kingsize-Bett und Flachbildschirm","en":"This is a nice room with as kingsize bed and flat screen"},"maxPersons":4,"name":{"de":"Doppelzimmer","en":"Double Room"},"rank":2}

Used by (request): [InventoryUnit-groupsByIdPut](../../ops/inventory/InventoryUnit-groupsByIdPut.md)
