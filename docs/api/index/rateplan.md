# rateplan (45 ops)
Back: [index.md](../index.md) | Op files: `../ops/rateplan/<opId>.md` | Schemas: `../schemas/rateplan/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### AgeCategory
GET /settings/v1/age-categories - Get an age category list [SettingsAge-categoriesGet] -> AgeCategoryListModel | R | req: propertyId
POST /settings/v1/age-categories - Create an age category [SettingsAge-categoriesPost] -> AgeCategoryCreatedModel | W | body: CreateAgeCategoryModel
GET /settings/v1/age-categories/{id} - Get an age category [SettingsAge-categoriesByIdGet] -> AgeCategoryModel | R | req: id
DELETE /settings/v1/age-categories/{id} - Delete an age category [SettingsAge-categoriesByIdDelete] -> 204 | D | req: id
PATCH /settings/v1/age-categories/{id} - Allows to modify properties of an age category [SettingsAge-categoriesByIdPatch] -> 204 | W | req: id | body: Operation[]
### CancellationPolicy
GET /rateplan/v1/cancellation-policies - Get all cancellation policies. [RateplanCancellation-policiesGet] -> CancellationPolicyListModel | R
POST /rateplan/v1/cancellation-policies - Create a cancellation policy. [RateplanCancellation-policiesPost] -> CancellationPolicyCreatedModel | W | body: CreateCancellationPolicyModel
GET /rateplan/v1/cancellation-policies/{id} - Get a specific cancellation policy. [RateplanCancellation-policiesByIdGet] -> CancellationPolicyModel | R | req: id
DELETE /rateplan/v1/cancellation-policies/{id} - Delete a cancellation policy [RateplanCancellation-policiesByIdDelete] -> 204 | D | req: id
PATCH /rateplan/v1/cancellation-policies/{id} - Allows to modify properties of a cancellation policy [RateplanCancellation-policiesByIdPatch] -> 204 | W | req: id | body: Operation[]
### Company
GET /rateplan/v1/companies - Get a list of companies [RateplanCompaniesGet] -> CompanyListModel | R
POST /rateplan/v1/companies - Create a company [RateplanCompaniesPost] -> CompanyCreatedModel | W | body: CreateCompanyModel
GET /rateplan/v1/companies/{id} - Get a company [RateplanCompaniesByIdGet] -> CompanyModel | R | req: id
DELETE /rateplan/v1/companies/{id} - Delete a company [RateplanCompaniesByIdDelete] -> 204 | D | req: id
PATCH /rateplan/v1/companies/{id} - Modify a company [RateplanCompaniesByIdPatch] -> 204 | W | req: id | body: Operation[]
### CorporateCodes
GET /rateplan/v1/corporate-codes/codes - Returns a list of corporate codes. [RateplanCorporate-codesCodesGet] -> CorporateCodeListModel | R
### NoShowPolicy
GET /rateplan/v1/no-show-policies - Get all no-show policies. [RateplanNo-show-policiesGet] -> NoShowPolicyListModel | R
POST /rateplan/v1/no-show-policies - Create a no-show policy. [RateplanNo-show-policiesPost] -> NoShowPolicyCreatedModel | W | body: CreateNoShowPolicyModel
GET /rateplan/v1/no-show-policies/{id} - Get a specific no-show policy. [RateplanNo-show-policiesByIdGet] -> NoShowPolicyModel | R | req: id
DELETE /rateplan/v1/no-show-policies/{id} - Delete a no-show policy [RateplanNo-show-policiesByIdDelete] -> 204 | D | req: id
PATCH /rateplan/v1/no-show-policies/{id} - Allows to modify properties of a no-show policy [RateplanNo-show-policiesByIdPatch] -> 204 | W | req: id | body: Operation[]
### PromoCodes
GET /rateplan/v1/promo-codes/codes - Returns a list of promo codes. [RateplanPromo-codesCodesGet] -> PromoCodeListModel | R
### Rate
GET /rateplan/v1/rate-plans/{id}/rates - Returns a list of rates. [RateplanRate-plansByIdRatesGet] -> RateListModel | R | req: id,from,to
PUT /rateplan/v1/rate-plans/{id}/rates - Initializes and changes the rates for the rate plan. [RateplanRate-plansByIdRatesPut] -> 204 | W | req: id | body: ReplaceRateListModel
DELETE /rateplan/v1/rate-plans/{id}/rates - Deletes the rates for the rate plan [RateplanRate-plansByIdRatesDelete] -> 204 | D | req: id,from,to
PATCH /rateplan/v1/rate-plans/{id}/rates - Allows to patch multiple rates of a single rate plan. [RateplanRate-plansByIdRatesPatch] -> 204 | W | req: id | body: RatesPatchRequestModel
GET /rateplan/v1/rate-plans/{id}/rates/$count - Returns the number of rates for a specific rate plan within the specifed time range. [RateplanRate-plansByIdRates$countGet] -> CountModel | R | req: id,from,to
PATCH /rateplan/v1/rates - Allows to patch the rates of multiple rate plans. [RateplanRatesPatch] -> 204 | W | req: ratePlanIds,from,to | body: Operation[]
### RatePlan
GET /rateplan/v1/rate-plans - Get a rate plan list [RateplanRate-plansGet] -> RatePlanListModel | R
POST /rateplan/v1/rate-plans - Create a rate plan [RateplanRate-plansPost] -> RatePlanCreatedModel | W | body: CreateRatePlanModel
DELETE /rateplan/v1/rate-plans - Delete multiple rate plans [RateplanRate-plansDelete] -> 204 | D | req: ratePlanIds
PATCH /rateplan/v1/rate-plans - Allows to patch one or more rate plans [RateplanRate-plansPatch] -> 204 | W | req: ratePlanIds | body: Operation[]
GET /rateplan/v1/rate-plans/$count - Returns number of rate plans [RateplanRate-plans$countGet] -> CountModel | R
GET /rateplan/v1/rate-plans/{id} - Get a rate plan [RateplanRate-plansByIdGet] -> RatePlanModel | R | req: id
PUT /rateplan/v1/rate-plans/{id} - Replace a rate plan [RateplanRate-plansByIdPut] -> 204 | W | req: id | body: ReplaceRatePlanModel
DELETE /rateplan/v1/rate-plans/{id} - Delete a rate plan [RateplanRate-plansByIdDelete] -> 204 | D | req: id
HEAD /rateplan/v1/rate-plans/{id} - Check if a rate plan exists [RateplanRate-plansByIdHead] -> 200 | R | req: id
### RatePlanActions
PUT /rateplan/v1/rate-plan-actions/{id}/archive - Archive a rate plan [RateplanRate-plan-actionsByIdArchivePut] -> 204 | D | req: id
### Service
GET /rateplan/v1/services - Get all services. [RateplanServicesGet] -> ServiceListModel | R
POST /rateplan/v1/services - Create a service. [RateplanServicesPost] -> ServiceCreatedModel | W | body: CreateServiceModel
GET /rateplan/v1/services/$count - Returns number of services. [RateplanServices$countGet] -> CountModel | R
GET /rateplan/v1/services/{id} - Get a specific service. [RateplanServicesByIdGet] -> ServiceModel | R | req: id
DELETE /rateplan/v1/services/{id} - Delete a service [RateplanServicesByIdDelete] -> 204 | D | req: id
PATCH /rateplan/v1/services/{id} - Modify a service. [RateplanServicesByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /rateplan/v1/services/{id} - Check if a service exists [RateplanServicesByIdHead] -> 200 | R | req: id
