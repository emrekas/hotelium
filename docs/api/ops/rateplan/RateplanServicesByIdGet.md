# GET /rateplan/v1/services/{id}
RateplanServicesByIdGet | service: rateplan | tag: Service | kind: read
Summary: Get a specific service.
Get a specific service.
Auth: oauth2, any of scopes: services.read, setup.read, setup.manage, admin | fine-grained permission: core.services.read

## Parameters
- id (path, string, req) - The id of the service.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)
- expand (query, array<string>, opt) enum: property - List of all embedded resources that should be expanded in the response. Possible values are: property. All other values will be silently ignored.

## Responses
200 Success. -> [ServiceModel](../../schemas/rateplan/ServiceModel.md)
- id (string, req) - The service id
- code (string, req) - The code for the service
- name (map<string,string>, req) - The name for the service
- description (map<string,string>, req) - The description for the service
- defaultGrossPrice ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- pricingUnit (string, req) enum: Room|Person - Defines the granularity (room, person) for which this item is offered and priced
- postNextDay (boolean, req) - Whether the service is delivered and posted on the same business date as the accommodation, or on the next day.
- availability ([AvailabilityModel](../../schemas/rateplan/AvailabilityModel.md), req)
  - mode (string, req) enum: Arrival|Departure|Daily - You can choose if the service will only be offered for the arrival or departure time slice like early check-in or a final cleaning service. You can also define a service that is available to be booked for the whole stay. The property defaults to 'Daily'.
  - quantity (integer(int32), null) - Quota/Limit for service. By default service is unlimited.
  - daysOfWeek (array<string>, null) enum: Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday - You can choose if the service should be available for specific days of the week
- accountingConfigs (array<[ServiceAccountingConfigModel](../../schemas/rateplan/ServiceAccountingConfigModel.md)>, req) - The collection of accounting configs with validity periods. A config that splits revenue across several sub-accounts carries that split in `revenueAllocation` and leaves the VAT type empty.
  - vatType (string, null) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
  - subAccountId (string, null) - The sub-accounts id
  - revenueAllocation (array<[RevenueAllocationModel](../../schemas/rateplan/RevenueAllocationModel.md)>, null) - Revenue allocation for the service
  - serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type
  - validFrom (string(date), req) - Which date this configuration is valid from
- property ([EmbeddedPropertyModel](../../schemas/rateplan/EmbeddedPropertyModel.md), req)
  - id (string, req) - The property id
  - code (string, null) - The code for the property that can be shown in reports and table views
  - name (string, null) - The name for the property
  - description (string, ro, null) - The description for the property
- channelCodes (array<string>, null) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through. When no channels are defined, the service is sold only in a package
- ageCategoryId (string, null) - The id of the age category associated with this service.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ServiceModel](../../schemas/rateplan/ServiceModel.md) ; needs: id <- [RateplanServicesGet](RateplanServicesGet.md), [RateplanServicesPost](RateplanServicesPost.md)
