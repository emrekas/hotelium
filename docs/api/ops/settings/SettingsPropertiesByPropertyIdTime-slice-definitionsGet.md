# GET /settings/v1/properties/{propertyId}/time-slice-definitions
SettingsPropertiesByPropertyIdTime-slice-definitionsGet | service: settings | tag: TimeSliceDefinitions | kind: read
Summary: Get time slice definitions
Get all time slice definitions for a property. A time slice definition specifies
the pattern for recurring time slots. The time slots define when reservations
in the property can start or end.
They are used in the rate plans when managing prices for renting out the units.
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.time_slice_definitions.read

## Parameters
- propertyId (path, string, req) - The id of the property.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Returns the time slice definitions. -> [TimeSliceDefinitionListModel](../../schemas/settings/TimeSliceDefinitionListModel.md)
- timeSliceDefinitions (array<[TimeSliceDefinitionModel](../../schemas/settings/TimeSliceDefinitionModel.md)>, req)
  - id (string, req)
  - name (string, req) [len 1..]
  - template (string, req) enum: DayUse|OverNight
  - checkInTime (string, req)
  - checkOutTime (string, req)
  - isUsed (boolean, req)
  - actions (array<[ActionModel[TimeSliceDefinitionAction,NotAllowedTimeSliceDefinitionActionReason]](../../schemas/settings/ActionModel_TimeSliceDefinitionAction_NotAllowedTimeSliceDefinitionActionReason.md)>, null)
- count (integer(int64), req) - Total count of items
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [TimeSliceDefinitionListModel](../../schemas/settings/TimeSliceDefinitionListModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [RateplanRate-plansPost](../rateplan/RateplanRate-plansPost.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdDelete](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdDelete.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch.md)
