# POST /inventory/v1/units/bulk
InventoryUnitsBulkPost | service: inventory | tag: Unit | kind: write
Summary: Create multiple units
Use this call to create multiple units, following a naming rule.
Auth: oauth2, any of scopes: units.create, setup.manage, admin | fine-grained permission: core.units.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [BulkCreateUnitsModel](../../schemas/inventory/BulkCreateUnitsModel.md)
- units (array<[CreateUnitModel](../../schemas/inventory/CreateUnitModel.md)>, req)
  - propertyId (string, req) - The id of the property where the unit will be created
  - name (string, req) [len 1..] - The name for the unit
  - description (map<string,string>, req) - The description for the unit
  - unitGroupId (string, null) - The id of the unit group
  - maxPersons (integer(int32), req) [range 1..] - Maximum number of persons for the unit
  - condition (string, null) enum: Clean|CleanToBeInspected|Dirty - Condition of the unit
  - attributes (array<[CreateUnitAttributeModel](../../schemas/inventory/CreateUnitAttributeModel.md)>, null) - Collection of user defined attributes of unit
  - connectedUnits (array<[CreateConnectedUnitModel](../../schemas/inventory/CreateConnectedUnitModel.md)>, null) - The list of units this unit is composed of

## Responses
200 Success. -> [BulkUnitsCreatedModel](../../schemas/inventory/BulkUnitsCreatedModel.md)
- ids (array<string>, req) - The unit ids

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [BulkCreateUnitsModel](../../schemas/inventory/BulkCreateUnitsModel.md), [BulkUnitsCreatedModel](../../schemas/inventory/BulkUnitsCreatedModel.md)
