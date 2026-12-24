# HEAD /inventory/v1/properties/{id}
InventoryPropertiesByIdHead | service: inventory | tag: Property | kind: read
Summary: Check if a property exists
Check if a property exists by id.
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: core.properties.read

## Parameters
- id (path, string, req) - The id of the property.

## Responses
200 The property exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md)
