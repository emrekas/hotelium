# rateplan/ServiceModel
type: object | 1 op

## Fields
- id (string, req) - The service id
- code (string, req) - The code for the service
- name (map<string,string>, req) - The name for the service
- description (map<string,string>, req) - The description for the service
- defaultGrossPrice ([MonetaryValueModel](MonetaryValueModel.md), req)
- pricingUnit (string, req) enum: Room|Person - Defines the granularity (room, person) for which this item is offered and priced
- postNextDay (boolean, req) - Whether the service is delivered and posted on the same business date as the accommodation, or on the next day.
- availability ([AvailabilityModel](AvailabilityModel.md), req)
- accountingConfigs (array<[ServiceAccountingConfigModel](ServiceAccountingConfigModel.md)>, req) - The collection of accounting configs with validity periods. A config that splits revenue across several sub-accounts carries that split in `revenueAllocation` and leaves the VAT type empty.
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- channelCodes (array<string>, null) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through. When no channels are defined, the service is sold only in a package
- ageCategoryId (string, null) - The id of the age category associated with this service.

Used by (response): [RateplanServicesByIdGet](../../ops/rateplan/RateplanServicesByIdGet.md)
