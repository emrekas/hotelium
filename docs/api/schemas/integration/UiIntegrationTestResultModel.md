# integration/UiIntegrationTestResultModel
type: object | 1 op

## Fields
- success (boolean)
- errorType (string, null) enum: HttpRequestToPrivateUrlError|ResponseDoesNotMeetJsonSchemaError|UrlIsNotValidError|ResponseContentFromPrivateUrlError
- errorMessage (string, null)
- errorContent (string, null)
- receivedResponse (string, null)

Used by (response): [IntegrationUi-integrationsByTargetById$testGet](../../ops/integration/IntegrationUi-integrationsByTargetById_testGet.md)
