# GET /integration/v1/ui-integrations/{target}
IntegrationUi-integrationsByTargetGet | service: integration | tag: UiIntegrations | kind: read
Summary: (none)
Auth: oauth2, any of scopes: integration:ui-integrations.admin, integration:ui-integrations.manage | fine-grained permission: integration.ui_integrations.read

## Parameters
- target (path, string, req) enum: DashboardPropertyContext|DashboardAccountContext|ReservationDetailsTab|BookingDetailsTab|GuestDetailsDialog|PropertyMenuReports|PropertyMenuApps|AccountMenuApps|CompanyDetailsTab

## Responses
200 OK -> [UiIntegrationListModel](../../schemas/integration/UiIntegrationListModel.md)
- uiIntegrations (array<[UiIntegrationItemModel](../../schemas/integration/UiIntegrationItemModel.md)>, req)
  - id (string, req) [len 1..]
  - code (string, req) [len 1..]
  - label (string, req) [len 1..]
  - labelTranslations (map<string,string>, null)
  - iconSource (string, null)
  - sourceUrl (string, req) [len 1..]
  - propertyIds (array<string>, null)
  - roles (array<string>, null)
  - sourceType (string, req) enum: Private|Public - Public source type means, that the browser can see the URL directly. This is true for instance, if you have Hybrid OAuth flow active. Private source type means, that the server will request from that source URL a public URL, which is pre-authenticated and forward that to the client.
  - target (string, req) enum: DashboardPropertyContext|DashboardAccountContext|ReservationDetailsTab|BookingDetailsTab|GuestDetailsDialog|PropertyMenuReports|PropertyMenuApps|AccountMenuApps|CompanyDetailsTab
- count (integer(int64), req)
204 No Content

## Errors
standard: 400 401 403 422 499 500 503 (see ../../errors.md)

Related: schemas: [UiIntegrationListModel](../../schemas/integration/UiIntegrationListModel.md) ; also used by: UiIntegrationListModel: [IntegrationUi-integrationsGet](IntegrationUi-integrationsGet.md) ; feeds: [IntegrationUi-integrationsByTargetById$testGet](IntegrationUi-integrationsByTargetById_testGet.md), [IntegrationUi-integrationsByTargetByIdDelete](IntegrationUi-integrationsByTargetByIdDelete.md), [IntegrationUi-integrationsByTargetByIdGet](IntegrationUi-integrationsByTargetByIdGet.md), [IntegrationUi-integrationsByTargetByIdPut](IntegrationUi-integrationsByTargetByIdPut.md)
