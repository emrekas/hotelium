# DELETE /settings/v1/properties/{propertyId}/time-slice-definitions/{id}
SettingsPropertiesByPropertyIdTime-slice-definitionsByIdDelete | service: settings | tag: TimeSliceDefinitions | kind: destructive
Summary: Delete a certain time slice definition
Use this call to delete a time slice definition. This is only possible if a time slice definition is not in-use
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.time_slice_definitions.delete

## Parameters
- propertyId (path, string, req) - The id of the property.
- id (path, string, req) - The id of the time slice definition.

## Responses
204 Deletion of the time slice definition was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [SettingsPropertiesByPropertyIdTime-slice-definitionsGet](SettingsPropertiesByPropertyIdTime-slice-definitionsGet.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsPost](SettingsPropertiesByPropertyIdTime-slice-definitionsPost.md); propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
