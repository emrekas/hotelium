# DELETE /integration/v1/ui-integrations/{target}/{id}
IntegrationUi-integrationsByTargetByIdDelete | service: integration | tag: UiIntegrations | kind: destructive
Summary: (none)
Auth: oauth2, any of scopes: integration:ui-integrations.admin, integration:ui-integrations.manage | fine-grained permission: integration.ui_integrations.delete

## Parameters
- target (path, string, req) enum: DashboardPropertyContext|DashboardAccountContext|ReservationDetailsTab|BookingDetailsTab|GuestDetailsDialog|PropertyMenuReports|PropertyMenuApps|AccountMenuApps|CompanyDetailsTab
- id (path, string, req)

## Responses

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [IntegrationUi-integrationsByTargetGet](IntegrationUi-integrationsByTargetGet.md), [IntegrationUi-integrationsByTargetPost](IntegrationUi-integrationsByTargetPost.md), [IntegrationUi-integrationsGet](IntegrationUi-integrationsGet.md)
