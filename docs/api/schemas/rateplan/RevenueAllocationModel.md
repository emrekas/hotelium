# rateplan/RevenueAllocationModel
type: object | 2 ops

## Fields
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
- subAccountId (string, null) - The custom sub-account ID
- percent (integer(int32), req) - The percentage of revenue allocated to the VAT type

Nested in: [ServiceAccountingConfigModel](ServiceAccountingConfigModel.md), [ServiceItemAccountingConfigModel](ServiceItemAccountingConfigModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/RevenueAllocationModel`
