# integration/UiIntegrationItemModel
type: object | 3 ops

## Fields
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

Used by (response): [IntegrationUi-integrationsByTargetByIdGet](../../ops/integration/IntegrationUi-integrationsByTargetByIdGet.md)
Nested in: [UiIntegrationListModel](UiIntegrationListModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses integration/UiIntegrationItemModel`
