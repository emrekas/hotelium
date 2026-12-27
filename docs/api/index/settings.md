# settings (35 ops)
Back: [index.md](../index.md) | Op files: `../ops/settings/<opId>.md` | Schemas: `../schemas/settings/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### CapturePolicies
GET /settings/v1/capture-policies - Get all capture policies. [SettingsCapture-policiesGet] -> CapturePolicyListModel | R
GET /settings/v1/capture-policies/{id} - Get a specific capture policy. [SettingsCapture-policiesByIdGet] -> CapturePolicyModel | R | req: id
PATCH /settings/v1/capture-policies/{id} - Allows to modify properties of a capture policy. [SettingsCapture-policiesByIdPatch] -> 204 | W | req: id | body: Operation[]
### CityTax
GET /settings/v1/city-tax - Get all city taxes. [SettingsCity-taxGet] -> CityTaxListModel | R
POST /settings/v1/city-tax - Create a city tax. [SettingsCity-taxPost] -> CityTaxCreatedModel | W | body: CreateCityTaxModel
GET /settings/v1/city-tax/{id} - Get a specific city tax. [SettingsCity-taxByIdGet] -> CityTaxModel | R | req: id
DELETE /settings/v1/city-tax/{id} - Delete a city tax [SettingsCity-taxByIdDelete] -> 204 | D | req: id
PATCH /settings/v1/city-tax/{id} - Allows to modify city tax [SettingsCity-taxByIdPatch] -> 204 | W | req: id | body: Operation[]
### CustomSubAccounts
GET /settings/v1/sub-accounts - Returns a list of all sub-accounts. [SettingsSub-accountsGet] -> CustomSubAccountsListModel | R | req: propertyId
POST /settings/v1/sub-accounts - Create a sub-account. [SettingsSub-accountsPost] -> CustomSubAccountCreatedModel | W | body: CreateCustomSubAccountModel
GET /settings/v1/sub-accounts/$count - Returns number of sub-accounts. [SettingsSub-accounts$countGet] -> CountModel | R | req: propertyId
GET /settings/v1/sub-accounts/{id} - Returns one sub-account. [SettingsSub-accountsByIdGet] -> CustomSubAccountModel | R | req: id
DELETE /settings/v1/sub-accounts/{id} - Delete a custom sub-account [SettingsSub-accountsByIdDelete] -> 204 | D | req: id
PATCH /settings/v1/sub-accounts/{id} - Allows to modify the name of the sub-account. [SettingsSub-accountsByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /settings/v1/sub-accounts/{id} - Check if the sub-account exists. [SettingsSub-accountsByIdHead] -> 200 | R | req: id
### FeatureSettings
GET /settings/v1/features/{propertyId} - Get feature settings for a property. [SettingsFeaturesByPropertyIdGet] -> FeatureSettingsModel | R | req: propertyId
PATCH /settings/v1/features/{propertyId} - Allows to modify feature settings [SettingsFeaturesByPropertyIdPatch] -> 204 | W | req: propertyId | body: Operation[]
### InvoiceAddress
GET /settings/v1/invoice-address - Get invoice addresses [SettingsInvoice-addressGet] -> InvoiceAddressListModel | R
PUT /settings/v1/invoice-address - Create or update invoice addresses for one or more properties. [SettingsInvoice-addressPut] -> 204 | W | req: propertyIds | body: InvoiceAddressCreateOrReplaceModel
PATCH /settings/v1/invoice-address - Change fields in the invoice address of one or more properties. [SettingsInvoice-addressPatch] -> 204 | W | req: propertyIds | body: Operation[]
### Languages
GET /settings/v1/languages - Get the language settings for the account [SettingsLanguagesGet] -> LanguagesModel | R
PUT /settings/v1/languages - Replaces the language settings for the account [SettingsLanguagesPut] -> 204 | W | body: ReplaceLanguagesModel
### MarketSegment
GET /settings/v1/market-segments - Returns a list of all market segments, filtered by the specified parameters. [SettingsMarket-segmentsGet] -> MarketSegmentListModel | R
POST /settings/v1/market-segments - Create a market segment [SettingsMarket-segmentsPost] -> MarketSegmentCreatedModel | W | body: CreateMarketSegmentModel
GET /settings/v1/market-segments/$count - Returns number of market segments. [SettingsMarket-segments$countGet] -> CountModel | R
GET /settings/v1/market-segments/{id} - Get a market segment. [SettingsMarket-segmentsByIdGet] -> MarketSegmentModel | R | req: id
DELETE /settings/v1/market-segments/{id} - Delete a market segment. [SettingsMarket-segmentsByIdDelete] -> 204 | D | req: id
PATCH /settings/v1/market-segments/{id} - Allows to modify market segment. [SettingsMarket-segmentsByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /settings/v1/market-segments/{id} - Check if a market segment exists. [SettingsMarket-segmentsByIdHead] -> 200 | R | req: id
### PropertySettings
GET /settings/v1/properties/{id} - Get property settings [SettingsPropertiesByIdGet] -> PropertySettingsModel | R | req: id
### TimeSliceDefinitions
GET /settings/v1/properties/{propertyId}/time-slice-definitions - Get time slice definitions [SettingsPropertiesByPropertyIdTime-slice-definitionsGet] -> TimeSliceDefinitionListModel | R | req: propertyId
POST /settings/v1/properties/{propertyId}/time-slice-definitions - Creates a time slice definition [SettingsPropertiesByPropertyIdTime-slice-definitionsPost] -> TimeSliceDefinitionCreatedModel | W | req: propertyId | body: CreateTimeSliceDefinitionModel
GET /settings/v1/properties/{propertyId}/time-slice-definitions/{id} - Get a specific time slice definition [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdGet] -> TimeSliceDefinitionModel | R | req: propertyId,id
DELETE /settings/v1/properties/{propertyId}/time-slice-definitions/{id} - Delete a certain time slice definition [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdDelete] -> 204 | D | req: propertyId,id
PATCH /settings/v1/properties/{propertyId}/time-slice-definitions/{id} - Modifies a specific time slice definition for the property [SettingsPropertiesByPropertyIdTime-slice-definitionsByIdPatch] -> 204 | W | req: propertyId,id | body: Operation[]
