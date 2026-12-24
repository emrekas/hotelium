# GET /inventory/v1/unit-attributes
InventoryUnit-attributesGet | service: inventory | tag: UnitAttribute | kind: read
Summary: Get unit attribute list
Get unit attribute list
Auth: oauth2, any of scopes: unitattributes.read, setup.read, setup.manage, admin | fine-grained permission: core.unit_attributes.read

## Parameters
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Returns unit attribute list for given account -> [UnitAttributeDefinitionListModel](../../schemas/inventory/UnitAttributeDefinitionListModel.md)
- unitAttributes (array<[UnitAttributeDefinitionModel](../../schemas/inventory/UnitAttributeDefinitionModel.md)>, req) - List of unit attributes
  - id (string, req) - The id of the unit attribute
  - name (string, req) [len 1..] - The name of the unit attribute
  - description (string, null) - The description of the unit attribute
- count (integer(int64), req) - Total count of items
204 No unit attributes present for given account

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [UnitAttributeDefinitionListModel](../../schemas/inventory/UnitAttributeDefinitionListModel.md)
