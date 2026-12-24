# POST /rateplan/v1/services
RateplanServicesPost | service: rateplan | tag: Service | kind: write
Summary: Create a service.
Create a service.
Auth: oauth2, any of scopes: services.create, setup.manage, admin | fine-grained permission: core.services.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateServiceModel](../../schemas/rateplan/CreateServiceModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the service that can be shown in reports and table views
- name (map<string,string>, req) - The name for the service
- description (map<string,string>, req) - The description for the service
- propertyId (string, req) - The id of the property where the item will be created
- defaultGrossPrice ([MonetaryValueModel](../../schemas/rateplan/MonetaryValueModel.md), req)
  - amount (number(double), req)
  - currency (string, req)
- pricingUnit (string, req) enum: Room|Person - Defines the granularity for which this item is offered and priced.
- postNextDay (boolean, req) - Whether the service is delivered and posted on the same business date as the accommodation, or on the next day.
- availability ([AvailabilityModel](../../schemas/rateplan/AvailabilityModel.md))
  - mode (string, req) enum: Arrival|Departure|Daily - You can choose if the service will only be offered for the arrival or departure time slice like early check-in or a final cleaning service. You can also define a service that is available to be booked for the whole stay. The property defaults to 'Daily'.
  - quantity (integer(int32), null) - Quota/Limit for service. By default service is unlimited.
  - daysOfWeek (array<string>, null) enum: Monday|Tuesday|Wednesday|Thursday|Friday|Saturday|Sunday - You can choose if the service should be available for specific days of the week
- channelCodes (array<string>, null) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through. When no channels are defined, the service is sold only in a package
- accountingConfigs (array<[AccountingConfigModel](../../schemas/rateplan/AccountingConfigModel.md)>, null) - The collection of accounting configs with validity periods. This is a temporary field, avoid using it.
  - vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
  - serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type
  - subAccountId (string, null) - The sub-accounts id
  - validFrom (string(date), req) - Which date this configuration is valid from
- ageCategoryId (string, null) - The id of the age category associated with this service.

## Responses
201 Service successfully created. -> [ServiceCreatedModel](../../schemas/rateplan/ServiceCreatedModel.md) [headers: Location]
- id (string, req) - The item id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateServiceModel](../../schemas/rateplan/CreateServiceModel.md), [ServiceCreatedModel](../../schemas/rateplan/ServiceCreatedModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [BookingReservation-actionsByIdBook-service$forcePut](../booking/BookingReservation-actionsByIdBook-service_forcePut.md), [BookingReservation-actionsByIdBook-servicePut](../booking/BookingReservation-actionsByIdBook-servicePut.md), [BookingReservationsByIdServicesDelete](../booking/BookingReservationsByIdServicesDelete.md), [RateplanServicesByIdDelete](RateplanServicesByIdDelete.md), [RateplanServicesByIdGet](RateplanServicesByIdGet.md), [RateplanServicesByIdHead](RateplanServicesByIdHead.md), +2 more
