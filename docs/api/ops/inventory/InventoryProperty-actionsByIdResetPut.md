# PUT /inventory/v1/property-actions/{id}/reset
InventoryProperty-actionsByIdResetPut | service: inventory | tag: PropertyActions | kind: destructive
Summary: Reset a test property and delete all transactional data
Use this endpoint to delete all transactional data related to some test property
This operation deletes all transactional data related to the specified property. The property must be in 'Test' status.
Auth: oauth2, any of scopes: properties.manage, setup.manage, admin | fine-grained permission: core.properties.reset

## Parameters
- id (path, string, req) - The id of the property

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md)
