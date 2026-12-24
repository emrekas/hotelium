# GET /settings/v1/properties/{propertyId}/time-slice-definitions/{id}
SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet | service: settings | tag: TimeSliceDefinitions | kind: read
Summary: Get a specific time slice definition
Get a specific time slice definition for a property. A time slice definition specifies
the pattern for recurring time slots. The time slots define when reservations
in the property can start or end.
It is used in the rate plans when managing prices for renting out the units.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.time_slice_definitions.read

## Parameters
- propertyId (path, string, req) - The id of the property.
- id (path, string, req) - The id of the time slice definition.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Returns the time slice definition. -> [TimeSliceDefinitionModel](../../schemas/settings/TimeSliceDefinitionModel.md)
- id (string, req)
- name (string, req) [len 1..]
- template (string, req) enum: DayUse|OverNight
- checkInTime (string, req)
- checkOutTime (string, req)
- isUsed (boolean, req)
- actions (array<[ActionModel[TimeSliceDefinitionAction,NotAllowedTimeSliceDefinitionActionReason]](../../schemas/settings/ActionModel_TimeSliceDefinitionAction_NotAllowedTimeSliceDefinitionActionReason.md)>, null)
  - action (string, req) enum: ModifyCheckInCheckOutTime|Delete
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedTimeSliceDefinitionActionReason]](../../schemas/settings/ActionReasonModel_NotAllowedTimeSliceDefinitionActionReason.md)>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [TimeSliceDefinitionModel](../../schemas/settings/TimeSliceDefinitionModel.md) ; needs: id <- [SettingsPropertiesByPropertyIdTime-slice-definitionsGet](SettingsPropertiesByPropertyIdTime-slice-definitionsGet.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsPost](SettingsPropertiesByPropertyIdTime-slice-definitionsPost.md); propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
