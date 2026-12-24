# PATCH /inventory/v1/properties/{id}
InventoryPropertiesByIdPatch | service: inventory | tag: Property | kind: write
Summary: Allows to modify property
Here's a list of allowed operations:
- Replace Name
- Add, replace and remove Description
- Replace CompanyName
- Add, replace and remove ManagingDirectors
- Replace CommercialRegisterEntry
- Replace TaxId
- Replace Location
- Add, replace and remove BankAccount
- Replace PaymentTerms
- Set IsTemplate
Auth: oauth2, any of scopes: properties.manage, setup.manage, admin | fine-grained permission: core.properties.modify

## Parameters
- id (path, string, req) - The id of the property.

## Request body (required): array<[Operation](../../schemas/inventory/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/inventory/Operation.md) ; also used by: Operation: [InventoryUnit-attributesByIdPatch](InventoryUnit-attributesByIdPatch.md), [InventoryUnitsByIdPatch](InventoryUnitsByIdPatch.md), [InventoryUnitsPatch](InventoryUnitsPatch.md) ; needs: id <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md)
