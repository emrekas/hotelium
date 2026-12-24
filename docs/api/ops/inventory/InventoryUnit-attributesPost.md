# POST /inventory/v1/unit-attributes
InventoryUnit-attributesPost | service: inventory | tag: UnitAttribute | kind: write
Summary: Create a unit attribute
Use this call to create a new unit attribute.
Auth: oauth2, any of scopes: unitattributes.create, setup.manage, admin | fine-grained permission: core.unit_attributes.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateUnitAttributeDefinitionModel](../../schemas/inventory/CreateUnitAttributeDefinitionModel.md)
- name (string, req) [len 1..50] - The name of the unit attribute
- description (string, null) - The description of the unit attribute

## Responses
201 Creation of the new unit attribute was successful. -> [UnitAttributeDefinitionCreatedModel](../../schemas/inventory/UnitAttributeDefinitionCreatedModel.md) [headers: Location]
- id (string, req) - The unit attribute id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateUnitAttributeDefinitionModel](../../schemas/inventory/CreateUnitAttributeDefinitionModel.md), [UnitAttributeDefinitionCreatedModel](../../schemas/inventory/UnitAttributeDefinitionCreatedModel.md)
