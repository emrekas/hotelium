# GET /inventory/v1/unit-attributes/{id}
InventoryUnit-attributesByIdGet | service: inventory | tag: UnitAttribute | kind: read
Summary: Get unit attribute by id
Get unit attribute by id
Auth: oauth2, any of scopes: unitattributes.read, setup.read, setup.manage, admin | fine-grained permission: core.unit_attributes.read

## Parameters
- id (path, string, req) - The id of the unit attribute

## Responses
200 Returns unit attribute with specified id -> [UnitAttributeDefinitionModel](../../schemas/inventory/UnitAttributeDefinitionModel.md)
- id (string, req) - The id of the unit attribute
- name (string, req) [len 1..] - The name of the unit attribute
- description (string, null) - The description of the unit attribute

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [UnitAttributeDefinitionModel](../../schemas/inventory/UnitAttributeDefinitionModel.md) ; needs: id <- [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [InventoryUnitsByIdGet](InventoryUnitsByIdGet.md), [InventoryUnitsGet](InventoryUnitsGet.md)
