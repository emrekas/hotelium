# rateplan/ServiceItemModel
type: object | 1 op

## Fields
- id (string, req) - Id
- name (string, req) [len 1..] - The name in the language of the `Accept-Language` header, or in the property's default language when there is no translation for it. Not affected by `languages`.
- code (string, req) - The code for the service
- description (string, req) [len 1..] - The description in the language of the `Accept-Language` header, or in the property's default language when there is no translation for it. Not affected by `languages`.
- names (map<string,string>, null) - Name translations for the languages requested via `languages`, or for the `Accept-Language` header when `languages` is omitted.
- descriptions (map<string,string>, null) - Description translations for the languages requested via `languages`, or for the `Accept-Language` header when `languages` is omitted.
- defaultGrossPrice ([MonetaryValueModel](MonetaryValueModel.md), req)
- pricingUnit (string) enum: Room|Person - Defines per which unit (flat, room, person) this item is offered and priced
- postNextDay (boolean, req) - Whether the service is delivered and posted on the same business date as the accommodation, or on the next day.
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type, used by accounting to determine the correct revenue account
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The vat type, used by accounting to determine the correct vat amount and account
- availability ([AvailabilityModel](AvailabilityModel.md), req)
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- subAccountId (string, null) - ID of the custom sub-account, used by accounting to determine the correct revenue account
- accountingConfig ([ServiceItemAccountingConfigModel](ServiceItemAccountingConfigModel.md))
- channelCodes (array<string>, null) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - The channel codes the service is sold through
- ageCategoryId (string, null) - The id of the age category associated with this service.

Nested in: [ServiceListModel](ServiceListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/ServiceItemModel`
