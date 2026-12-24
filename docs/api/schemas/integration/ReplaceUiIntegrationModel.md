# integration/ReplaceUiIntegrationModel
type: object | 1 op

## Fields
- label (string, req) [len 1..] - Label to be displayed as the name of your integration. For example, this is the text that is displayed on your user's apps list.
- labelTranslations (map<string,string>, null) - Different translations for the integration label. You can provide as many translations as you want. You should only provide the iso code of the language for example 'en' for english and 'de' for German. No need for the country. If there is not a translation for a specific language, we will display the value of the Label as default.
- iconSource (string, null)
- sourceUrl (string, req) [len 1..]
- sourceType (string, req) enum: Private|Public - Public source type means, that the browser can see the URL directly. This is true for instance, if you have Hybrid OAuth flow active. Private source type means, that the server will request from that source URL a public URL, which is pre-authenticated and forward that to the client.
- propertyIds (array<string>, null) - List of Ids for the properties for which the integration is configured If the list is empty then the integration is configured for all properties Remark: Only applicable to non account level integrations
- roles (array<string>, null) - List of Roles for which the integration is configured to be used If the list is empty then the integration is configured for all roles

Example: {"iconSource":"https://www.myintegrationiconsource.com","label":"My Integration","labelTranslations":{"de":"Meine Integration","es":"Mi Integración"},"propertyIds":["BER","MUC"],"roles":["PROPERTYADMIN","FRONTDESK"],"sourceType":"Public","sourceUrl":"https://www.myintegration.com"}

Used by (request): [IntegrationUi-integrationsByTargetByIdPut](../../ops/integration/IntegrationUi-integrationsByTargetByIdPut.md)
