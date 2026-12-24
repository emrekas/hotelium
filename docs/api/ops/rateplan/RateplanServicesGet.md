# GET /rateplan/v1/services
RateplanServicesGet | service: rateplan | tag: Service | kind: read
Summary: Get all services.
Get the list of services.
Pass `languages` to return each service's name and description in those languages
(`names` and `descriptions`). `languages=all` returns every translation in one call.
Auth: oauth2, any of scopes: services.read, setup.read, setup.manage, admin | fine-grained permission: core.services.read

## Parameters
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2). Selects which translations are returned for each service. When omitted, the `Accept-Language` header is used.
- propertyId (query, string, opt) - Filter services by the specified property
- textSearch (query, string, opt) - This will filter all services for the provided free text. Currently it only looks up if the service name contains one of the provided values.
- onlySoldAsExtras (query, boolean, opt) - If set to true, return only services that can be sold as extras. Otherwise, it returns both, extras, and include-only.
- channelCodes (query, array<string>, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through
- serviceTypes (query, array<string>, opt) enum: Other|Accommodation|FoodAndBeverages - The service types offered
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: property - List of all embedded resources that should be expanded in the response. Possible values are: property. All other values will be silently ignored.

## Responses
200 Success. -> [ServiceListModel](../../schemas/rateplan/ServiceListModel.md)
- services (array<[ServiceItemModel](../../schemas/rateplan/ServiceItemModel.md)>, req) - List of packages
  - id (string, req) - Id
  - name (string, req) [len 1..] - The name in the language of the `Accept-Language` header, or in the property's default language when there is no translation for it. Not affected by `languages`.
  - code (string, req) - The code for the service
  - description (string, req) [len 1..] - The description in the language of the `Accept-Language` header, or in the property's default language when there is no translation for it. Not affected by `languages`.
  - names (map<string,string>, null) - Name translations for the languages requested via `languages`, or for the `Accept-Language` header when `languages` is omitted.
  - descriptions (map<string,string>, null) - Description translations for the languages requested via `languages`, or for the `Accept-Language` header when `languages` is omitted.
  - defaultGrossPrice ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md), req)
  - pricingUnit (string) enum: Room|Person - Defines per which unit (flat, room, person) this item is offered and priced
  - postNextDay (boolean, req) - Whether the service is delivered and posted on the same business date as the accommodation, or on the next day.
  - serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type, used by accounting to determine the correct revenue account
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The vat type, used by accounting to determine the correct vat amount and account
  - availability ([AvailabilityModel](../../schemas/rateplan/AvailabilityModel.md), req)
  - property ([EmbeddedPropertyModel](../../schemas/rateplan/EmbeddedPropertyModel.md), req)
  - subAccountId (string, null) - ID of the custom sub-account, used by accounting to determine the correct revenue account
  - accountingConfig ([ServiceItemAccountingConfigModel](../../schemas/rateplan/ServiceItemAccountingConfigModel.md))
  - channelCodes (array<string>, null) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through
  - ageCategoryId (string, null) - The id of the age category associated with this service.
- count (integer(int64), req) - Total count of items
204 No services could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ServiceListModel](../../schemas/rateplan/ServiceListModel.md) ; feeds: [BookingReservation-actionsByIdBook-service$forcePut](../booking/BookingReservation-actionsByIdBook-service_forcePut.md), [BookingReservation-actionsByIdBook-servicePut](../booking/BookingReservation-actionsByIdBook-servicePut.md), [BookingReservationsByIdServicesDelete](../booking/BookingReservationsByIdServicesDelete.md), [RateplanServicesByIdDelete](RateplanServicesByIdDelete.md), [RateplanServicesByIdGet](RateplanServicesByIdGet.md), [RateplanServicesByIdHead](RateplanServicesByIdHead.md), +6 more
