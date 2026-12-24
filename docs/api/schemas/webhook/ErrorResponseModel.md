# webhook/ErrorResponseModel
type: object | no ops

## Fields
- type (string) enum: HealthcheckFailed|EnabledForAnotherEndpoint|InvalidPropertyId
- message (string, ro, null)

Example: {"message":"Could not enable subscription for non responsive endpoint","type":"HealthcheckFailed"}

Used by: (no operation)
