# GET /settings/v1/properties/{id}
SettingsPropertiesByIdGet | service: settings | tag: PropertySettings | kind: read
Summary: Get property settings
Get base settings for a property.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.property_settings.read

## Parameters
- id (path, string, req) - The id of the property.

## Responses
200 Returns property settings. -> [PropertySettingsModel](../../schemas/settings/PropertySettingsModel.md)
- timeZone (string, req) [len 1..] - The time zone
- currency (string, req) - The currency a property works with.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PropertySettingsModel](../../schemas/settings/PropertySettingsModel.md) ; needs: id <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
