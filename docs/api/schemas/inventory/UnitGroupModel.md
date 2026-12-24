# inventory/UnitGroupModel
type: object | 1 op

## Fields
- id (string, req) - The unit group id
- code (string, req) - The code for the unit group that can be shown in reports and table views
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- name (map<string,string>, req) - The name for the unit group
- memberCount (integer(int32), req) - Number of units in this group
- description (map<string,string>, req) - The description for the unit group
- maxPersons (integer(int32), req) - Maximum number of persons for the unit group
- rank (integer(int32), null) - The unit group rank
- type (string, req) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - The unit group type
- connectedUnitGroups (array<[ConnectedUnitGroupModel](ConnectedUnitGroupModel.md)>, null) - The list of connected unit groups this unit group is composed of

Example: {"code":"DBL","description":{"de":"Dies ist ein schönes Zimmer mit Kingsize-Bett und Flachbildschirm","en":"This is a nice room with as kingsize bed and flat screen"},"id":"MUC-DBL","maxPersons":4,"memberCount":0,"name":{"de":"Doppelzimmer","en":"Double Room"},"property":{"code":"MUC","description":"This is the demo hotel Munich","id":"MUC","name":"Demo Hotel Munich"},"rank":2,"type":"BedRoom"}

Used by (response): [InventoryUnit-groupsByIdGet](../../ops/inventory/InventoryUnit-groupsByIdGet.md)
