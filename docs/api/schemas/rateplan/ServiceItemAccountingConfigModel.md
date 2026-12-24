# rateplan/ServiceItemAccountingConfigModel
type: object | 1 op

## Fields
- revenueAllocation (array<[RevenueAllocationModel](RevenueAllocationModel.md)>, null) - Revenue allocation for the service
- serviceType (string) enum: Other|Accommodation|FoodAndBeverages - The service type
- validFrom (string(date)) - Which date this configuration is valid from

Example: {"revenueAllocation":[{"percent":30,"subAccountId":"BEV","vatType":"Normal"},{"percent":70,"subAccountId":"FOOD","vatType":"Reduced"}],"serviceType":"FoodAndBeverages","state":"Unknown","validFrom":"2021-01-01"}

Nested in: [ServiceItemModel](ServiceItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/ServiceItemAccountingConfigModel`
