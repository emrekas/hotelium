# GET /inventory/v1/properties/$count
InventoryProperties$countGet | service: inventory | tag: Property | kind: read
Summary: Return total count of properties
Return total count of properties
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: core.properties.read

## Responses
200 Success -> [CountModel](../../schemas/inventory/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/inventory/CountModel.md) ; also used by: CountModel: [InventoryUnit-groups$countGet](InventoryUnit-groups_countGet.md), [InventoryUnits$countGet](InventoryUnits_countGet.md)
