# PUT /inventory/v1/property-actions/{id}/archive
InventoryProperty-actionsByIdArchivePut | service: inventory | tag: PropertyActions | kind: destructive
Summary: Archive a property
Use this endpoint to archive an existing live property
This operation set the IsArchived flag to true
Auth: oauth2, any of scopes: properties.manage, setup.manage, admin | fine-grained permission: core.properties.archive

## Parameters
- id (path, string, req) - The id of the property

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md)
