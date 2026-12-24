# POST /settings/v1/properties/{propertyId}/time-slice-definitions
SettingsPropertiesByPropertyIdTime-slice-definitionsPost | service: settings | tag: TimeSliceDefinitions | kind: write
Summary: Creates a time slice definition
Use this call to create a time slice definition.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.time_slice_definitions.create

## Parameters
- propertyId (path, string, req) - The id of the property.
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateTimeSliceDefinitionModel](../../schemas/settings/CreateTimeSliceDefinitionModel.md)
- name (string, req) [len 1..] - The name of the time slice definition
- template (string, req) enum: DayUse|OverNight - The choice between over-night, which will be from check-in to check-out time, or day-use, which is from check-out to check-in time
- checkInTime (string, req) - The check-in time for the time slice definition
- checkOutTime (string, req) - The check-out time for the time slice definition

## Responses
201 Creation of a new time slice definition was successful. -> [TimeSliceDefinitionCreatedModel](../../schemas/settings/TimeSliceDefinitionCreatedModel.md) [headers: Location]
- id (string, req)

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateTimeSliceDefinitionModel](../../schemas/settings/CreateTimeSliceDefinitionModel.md), [TimeSliceDefinitionCreatedModel](../../schemas/settings/TimeSliceDefinitionCreatedModel.md) ; needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [RateplanRate-plansPost](../rateplan/RateplanRate-plansPost.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdDelete](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdDelete.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet.md), [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch](SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch.md)
