# PATCH /settings/v1/properties/{propertyId}/time-slice-definitions/{id}
SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch | service: settings | tag: TimeSliceDefinitions | kind: write
Summary: Modifies a specific time slice definition for the property
Use this call to modify a time slice definition of the property.
Here is the list of operations that are currently allowed:
- Replace Name
- Replace CheckInTime (only possible if the time slice definition is not in-use)
- Replace CheckOutTime (only possible if the time slice definition is not in-use)
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.time_slice_definitions.modify

## Parameters
- propertyId (path, string, req) - The id of the property.
- id (path, string, req) - The id of the time slice definition.

## Request body (required): array<[Operation](../../schemas/settings/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Time slice definition was successfully modified.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/settings/Operation.md) ; also used by: Operation: [SettingsCapture-policiesByIdPatch](SettingsCapture-policiesByIdPatch.md), [SettingsCity-taxByIdPatch](SettingsCity-taxByIdPatch.md), [SettingsFeaturesByPropertyIdPatch](SettingsFeaturesByPropertyIdPatch.md), [SettingsInvoice-addressPatch](SettingsInvoice-addressPatch.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md), +1 more ; needs: id <- [SettingsPropertiesByPropertyIdTime-slice-definitionsGet](SettingsPropertiesByPropertyIdTime-slice-definitionsGet.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsPost](SettingsPropertiesByPropertyIdTime-slice-definitionsPost.md); propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
