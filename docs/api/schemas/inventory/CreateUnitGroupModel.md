# inventory/CreateUnitGroupModel
type: object | 1 op

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the unit group that can be shown in reports and table views
- propertyId (string, req) - The id of the property where unit group will be created
- name (map<string,string>, req) - The name for the unit group
- description (map<string,string>, req) - The description for the unit group
- maxPersons (integer(int32), req) [range 1..] - Maximum number of persons for the unit group
- rank (integer(int32), null) [range 1..] - The unit group rank Restrictions: - Should be greater or equal to one
- type (string, null) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot - The unit group type
- connectedUnitGroups (array<[CreateConnectedUnitGroupModel](CreateConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of

Example: {"code":"DBL","description":{"de":"Dies ist ein schönes Zimmer mit Kingsize-Bett und Flachbildschirm","en":"This is a nice room with as kingsize bed and flat screen"},"maxPersons":4,"name":{"de":"Doppelzimmer","en":"Double Room"},"propertyId":"MUC","rank":1,"type":"BedRoom"}

Used by (request): [InventoryUnit-groupsPost](../../ops/inventory/InventoryUnit-groupsPost.md)
