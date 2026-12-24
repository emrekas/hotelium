# PUT /inventory/v1/property-actions/{id}/set-live
InventoryProperty-actionsByIdSet-livePut | service: inventory | tag: PropertyActions | kind: write
Summary: Move property to live
Use this endpoint to move an existing test property to live
This operation changes the property status to 'Live'
Auth: oauth2, any of scopes: properties.manage, setup.manage, admin | fine-grained permission: core.properties.set_live

## Parameters
- id (path, string, req) - The id of the property

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md)
