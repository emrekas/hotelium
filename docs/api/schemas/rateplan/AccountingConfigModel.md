# rateplan/AccountingConfigModel
type: object | 5 ops

## Fields
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type
- subAccountId (string, null) - The sub-accounts id
- validFrom (string(date), req) - Which date this configuration is valid from

Example: {"serviceType":"FoodAndBeverages","state":"Unknown","subAccountId":"ALCO","validFrom":"2021-01-01","vatType":"Normal"}

Nested in: [CreateRatePlanModel](CreateRatePlanModel.md), [CreateServiceModel](CreateServiceModel.md), [RatePlanItemModel](RatePlanItemModel.md), [RatePlanModel](RatePlanModel.md), [ReplaceRatePlanModel](ReplaceRatePlanModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses rateplan/AccountingConfigModel`
