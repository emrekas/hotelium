# rateplan/CreateServiceModel
type: object | 1 op

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the service that can be shown in reports and table views
- name (map<string,string>, req) - The name for the service
- description (map<string,string>, req) - The description for the service
- propertyId (string, req) - The id of the property where the item will be created
- defaultGrossPrice ([MonetaryValueModel](MonetaryValueModel.md), req)
- pricingUnit (string, req) enum: Room|Person - Defines the granularity for which this item is offered and priced.
- postNextDay (boolean, req) - Whether the service is delivered and posted on the same business date as the accommodation, or on the next day.
- availability ([AvailabilityModel](AvailabilityModel.md))
- channelCodes (array<string>, null) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through. When no channels are defined, the service is sold only in a package
- accountingConfigs (array<[AccountingConfigModel](AccountingConfigModel.md)>, null) - The collection of accounting configs with validity periods. This is a temporary field, avoid using it.
- ageCategoryId (string, null) - The id of the age category associated with this service.

Used by (request): [RateplanServicesPost](../../ops/rateplan/RateplanServicesPost.md)
