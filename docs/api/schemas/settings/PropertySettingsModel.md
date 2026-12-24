# settings/PropertySettingsModel
type: object | 1 op

## Fields
- timeZone (string, req) [len 1..] - The time zone
- currency (string, req) - The currency a property works with.

Example: {"currency":"EUR","timeZone":"Europe/Berlin"}

Used by (response): [SettingsPropertiesByIdGet](../../ops/settings/SettingsPropertiesByIdGet.md)
