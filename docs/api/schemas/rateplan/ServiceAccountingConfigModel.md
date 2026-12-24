# rateplan/ServiceAccountingConfigModel
type: object | 1 op
Accounting config returned by v1 `GetService`. Same fields as Apaleo.Api.Modules.RatePlan.Models.Service.ServiceAccountingConfigUnstableModel, without marking `vatType` and `subAccountId` obsolete.

## Fields
- vatType (string, null) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
- subAccountId (string, null) - The sub-accounts id
- revenueAllocation (array<[RevenueAllocationModel](RevenueAllocationModel.md)>, null) - Revenue allocation for the service
- serviceType (string, req) enum: Other|Accommodation|FoodAndBeverages - The service type
- validFrom (string(date), req) - Which date this configuration is valid from

Example: {"revenueAllocation":[{"percent":30,"subAccountId":"BEV","vatType":"Normal"},{"percent":70,"subAccountId":"FOOD","vatType":"Reduced"}],"serviceType":"FoodAndBeverages","validFrom":"2021-01-01"}

Nested in: [ServiceModel](ServiceModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/ServiceAccountingConfigModel`
