# GET /integration/v1/ui-integrations/{target}/{id}/$test
IntegrationUi-integrationsByTargetById$testGet | service: integration | tag: UiIntegrations | kind: read
Summary: Tests a private source integration.
Tests that the process of getting the public url from the provided url is done correctly.
If there are any errors with the process, it will provide information on what might have gone wrong.
Auth: oauth2, any of scopes: integration:ui-integrations.admin, integration:ui-integrations.manage

## Parameters
- target (path, string, req) enum: DashboardPropertyContext|DashboardAccountContext|ReservationDetailsTab|BookingDetailsTab|GuestDetailsDialog|PropertyMenuReports|PropertyMenuApps|AccountMenuApps|CompanyDetailsTab - Target for the integration.
- id (path, string, req) - Id of the integration to be tested

## Responses
200 The result of the test -> [UiIntegrationTestResultModel](../../schemas/integration/UiIntegrationTestResultModel.md)
- success (boolean)
- errorType (string, null) enum: HttpRequestToPrivateUrlError|ResponseDoesNotMeetJsonSchemaError|UrlIsNotValidError|ResponseContentFromPrivateUrlError
- errorMessage (string, null)
- errorContent (string, null)
- receivedResponse (string, null)

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)
custom: 422 The private integration could not be found or is a public integration -> [MessageItemCollection](../../schemas/integration/MessageItemCollection.md)

Related: schemas: [UiIntegrationTestResultModel](../../schemas/integration/UiIntegrationTestResultModel.md) ; needs: id <- [IntegrationUi-integrationsByTargetGet](IntegrationUi-integrationsByTargetGet.md), [IntegrationUi-integrationsByTargetPost](IntegrationUi-integrationsByTargetPost.md), [IntegrationUi-integrationsGet](IntegrationUi-integrationsGet.md)
