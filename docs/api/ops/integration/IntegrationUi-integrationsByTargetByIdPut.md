# PUT /integration/v1/ui-integrations/{target}/{id}
IntegrationUi-integrationsByTargetByIdPut | service: integration | tag: UiIntegrations | kind: write
Summary: (none)
Auth: oauth2, any of scopes: integration:ui-integrations.admin, integration:ui-integrations.manage | fine-grained permission: integration.ui_integrations.modify

## Parameters
- target (path, string, req) enum: DashboardPropertyContext|DashboardAccountContext|ReservationDetailsTab|BookingDetailsTab|GuestDetailsDialog|PropertyMenuReports|PropertyMenuApps|AccountMenuApps|CompanyDetailsTab
- id (path, string, req)

## Request body (required): [ReplaceUiIntegrationModel](../../schemas/integration/ReplaceUiIntegrationModel.md)
- label (string, req) [len 1..] - Label to be displayed as the name of your integration. For example, this is the text that is displayed on your user's apps list.
- labelTranslations (map<string,string>, null) - Different translations for the integration label. You can provide as many translations as you want. You should only provide the iso code of the language for example 'en' for english and 'de' for German. No need for the country. If there is not a translation for a specific language, we will display the value of the Label as default.
- iconSource (string, null)
- sourceUrl (string, req) [len 1..]
- sourceType (string, req) enum: Private|Public - Public source type means, that the browser can see the URL directly. This is true for instance, if you have Hybrid OAuth flow active. Private source type means, that the server will request from that source URL a public URL, which is pre-authenticated and forward that to the client.
- propertyIds (array<string>, null) - List of Ids for the properties for which the integration is configured If the list is empty then the integration is configured for all properties Remark: Only applicable to non account level integrations
- roles (array<string>, null) - List of Roles for which the integration is configured to be used If the list is empty then the integration is configured for all roles

## Responses
200 OK

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceUiIntegrationModel](../../schemas/integration/ReplaceUiIntegrationModel.md) ; needs: id <- [IntegrationUi-integrationsByTargetGet](IntegrationUi-integrationsByTargetGet.md), [IntegrationUi-integrationsByTargetPost](IntegrationUi-integrationsByTargetPost.md), [IntegrationUi-integrationsGet](IntegrationUi-integrationsGet.md)
