# GET /integration/v1/ui-integrations/{target}/{id}
IntegrationUi-integrationsByTargetByIdGet | service: integration | tag: UiIntegrations | kind: read
Summary: (none)
Auth: oauth2, any of scopes: integration:ui-integrations.admin, integration:ui-integrations.manage | fine-grained permission: integration.ui_integrations.read

## Parameters
- target (path, string, req) enum: DashboardPropertyContext|DashboardAccountContext|ReservationDetailsTab|BookingDetailsTab|GuestDetailsDialog|PropertyMenuReports|PropertyMenuApps|AccountMenuApps|CompanyDetailsTab
- id (path, string, req)

## Responses
200 OK -> [UiIntegrationItemModel](../../schemas/integration/UiIntegrationItemModel.md)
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

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [UiIntegrationItemModel](../../schemas/integration/UiIntegrationItemModel.md) ; needs: id <- [IntegrationUi-integrationsByTargetGet](IntegrationUi-integrationsByTargetGet.md), [IntegrationUi-integrationsByTargetPost](IntegrationUi-integrationsByTargetPost.md), [IntegrationUi-integrationsGet](IntegrationUi-integrationsGet.md)
