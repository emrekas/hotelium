# DELETE /inventory/v1/properties/{id}
InventoryPropertiesByIdDelete | service: inventory | tag: Property | kind: destructive
Summary: Deletes a property
Use this endpoint to delete a property and all related data: transactional, setup.
The property must be in 'Test' status.
Auth: oauth2, any of scopes: properties.manage, setup.manage, admin | fine-grained permission: core.properties.delete

## Parameters
- id (path, string, req) - The id of the property

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md)
