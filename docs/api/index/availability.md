# availability (7 ops)
Back: [index.md](../index.md) | Op files: `../ops/availability/<opId>.md` | Schemas: `../schemas/availability/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Availability
GET /availability/v1/properties/{id} - Get house-level overbooking for a given property. [AvailabilityPropertiesByIdGet] -> HouseOverbookingListModel | R | req: id,from,to,timeSliceTemplate,unitGroupType
PATCH /availability/v1/properties/{id} - Allows to modify availability of a given property. [AvailabilityPropertiesByIdPatch] -> 204 | W | req: id,from,to,timeSliceTemplate,unitGroupType | body: Operation[]
GET /availability/v1/services - Get a list of all available services in a property [AvailabilityServicesGet] -> AvailableServiceListModel | R | req: propertyId,from,to
GET /availability/v1/unit-groups - Get a list of all available unit groups in a property [AvailabilityUnit-groupsGet] -> AvailableUnitGroupListModel | R | req: propertyId,from,to
PATCH /availability/v1/unit-groups/{id} - Allows to modify the unit group availability [AvailabilityUnit-groupsByIdPatch] -> 204 | W | req: id,from,to,timeSliceTemplate | body: Operation[]
GET /availability/v1/units - Get a list of all available units in a property [AvailabilityUnitsGet] -> AvailableUnitListModel | R | req: propertyId,from,to
### ReservationAvailability
GET /availability/v1/reservations/{id}/units - Get a list of all available units for a reservation [AvailabilityReservationsByIdUnitsGet] -> AvailableUnitListModel | R | req: id
