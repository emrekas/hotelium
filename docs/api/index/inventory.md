# inventory (35 ops)
Back: [index.md](../index.md) | Op files: `../ops/inventory/<opId>.md` | Schemas: `../schemas/inventory/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Property
GET /inventory/v1/properties - Get a properties list [InventoryPropertiesGet] -> PropertyListModel | R
POST /inventory/v1/properties - Creates a property [InventoryPropertiesPost] -> PropertyCreatedModel | W | body: CreatePropertyModel
GET /inventory/v1/properties/$count - Return total count of properties [InventoryProperties$countGet] -> CountModel | R
GET /inventory/v1/properties/{id} - Get a property [InventoryPropertiesByIdGet] -> PropertyModel | R | req: id
DELETE /inventory/v1/properties/{id} - Deletes a property [InventoryPropertiesByIdDelete] -> 204 | D | req: id
PATCH /inventory/v1/properties/{id} - Allows to modify property [InventoryPropertiesByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /inventory/v1/properties/{id} - Check if a property exists [InventoryPropertiesByIdHead] -> 200 | R | req: id
### PropertyActions
PUT /inventory/v1/property-actions/{id}/archive - Archive a property [InventoryProperty-actionsByIdArchivePut] -> 204 | D | req: id
POST /inventory/v1/property-actions/{id}/clone - Clones a property [InventoryProperty-actionsByIdClonePost] -> PropertyCreatedModel | W | req: id | body: CreatePropertyModel
PUT /inventory/v1/property-actions/{id}/reset - Reset a test property and delete all transactional data [InventoryProperty-actionsByIdResetPut] -> 204 | D | req: id
PUT /inventory/v1/property-actions/{id}/set-live - Move property to live [InventoryProperty-actionsByIdSet-livePut] -> 204 | W | req: id
### Types
GET /inventory/v1/types/countries - Returns a list of supported countries. [InventoryTypesCountriesGet] -> CountryListModel | R
### Unit
GET /inventory/v1/units - Get a units list [InventoryUnitsGet] -> UnitListModel | R
POST /inventory/v1/units - Create a unit [InventoryUnitsPost] -> UnitCreatedModel | W | body: CreateUnitModel
PATCH /inventory/v1/units - Allows to patch one or more units [InventoryUnitsPatch] -> 204 | W | req: unitIds | body: Operation[]
GET /inventory/v1/units/$count - Returns number of units [InventoryUnits$countGet] -> CountModel | R
POST /inventory/v1/units/bulk - Create multiple units [InventoryUnitsBulkPost] -> BulkUnitsCreatedModel | W | body: BulkCreateUnitsModel
GET /inventory/v1/units/{id} - Get a unit [InventoryUnitsByIdGet] -> UnitModel | R | req: id
DELETE /inventory/v1/units/{id} - Delete a unit [InventoryUnitsByIdDelete] -> 204 | D | req: id
PATCH /inventory/v1/units/{id} - Allows to patch unit [InventoryUnitsByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /inventory/v1/units/{id} - Check if a unit exists [InventoryUnitsByIdHead] -> 200 | R | req: id
### UnitActions
PUT /inventory/v1/unit-actions/{id}/archive - Archive a unit [InventoryUnit-actionsByIdArchivePut] -> 204 | D | req: id
### UnitAttribute
GET /inventory/v1/unit-attributes - Get unit attribute list [InventoryUnit-attributesGet] -> UnitAttributeDefinitionListModel | R
POST /inventory/v1/unit-attributes - Create a unit attribute [InventoryUnit-attributesPost] -> UnitAttributeDefinitionCreatedModel | W | body: CreateUnitAttributeDefinitionModel
GET /inventory/v1/unit-attributes/{id} - Get unit attribute by id [InventoryUnit-attributesByIdGet] -> UnitAttributeDefinitionModel | R | req: id
DELETE /inventory/v1/unit-attributes/{id} - Deletes unit attribute [InventoryUnit-attributesByIdDelete] -> 204 | D | req: id
PATCH /inventory/v1/unit-attributes/{id} - Allows to modify unit attribute [InventoryUnit-attributesByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /inventory/v1/unit-attributes/{id} - Check if a unit attribute exists [InventoryUnit-attributesByIdHead] -> 200 | R | req: id
### UnitGroup
GET /inventory/v1/unit-groups - Get all unit groups, or all unit groups for a property [InventoryUnit-groupsGet] -> UnitGroupListModel | R
POST /inventory/v1/unit-groups - Create a unit group [InventoryUnit-groupsPost] -> UnitGroupCreatedModel | W | body: CreateUnitGroupModel
GET /inventory/v1/unit-groups/$count - Returns number of unit groups [InventoryUnit-groups$countGet] -> CountModel | R
GET /inventory/v1/unit-groups/{id} - Get a unit group [InventoryUnit-groupsByIdGet] -> UnitGroupModel | R | req: id
PUT /inventory/v1/unit-groups/{id} - Replace a unit group [InventoryUnit-groupsByIdPut] -> 204 | W | req: id | body: ReplaceUnitGroupModel
DELETE /inventory/v1/unit-groups/{id} - Delete a unit group [InventoryUnit-groupsByIdDelete] -> 204 | D | req: id
HEAD /inventory/v1/unit-groups/{id} - Check if a unit group exists [InventoryUnit-groupsByIdHead] -> 200 | R | req: id
