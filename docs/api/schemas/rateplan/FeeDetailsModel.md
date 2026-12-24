# rateplan/FeeDetailsModel
type: object | 6 ops

## Fields
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - VAT that applies for the fee
- fixedValue ([MonetaryValueModel](MonetaryValueModel.md))
- percentValue ([PercentValueModel](PercentValueModel.md))

Nested in: [CancellationPolicyItemModel](CancellationPolicyItemModel.md), [CancellationPolicyModel](CancellationPolicyModel.md), [CreateCancellationPolicyModel](CreateCancellationPolicyModel.md), [CreateNoShowPolicyModel](CreateNoShowPolicyModel.md), [NoShowPolicyItemModel](NoShowPolicyItemModel.md), [NoShowPolicyModel](NoShowPolicyModel.md)
Reaches 6 operation(s) through nesting; run `tools/spec uses rateplan/FeeDetailsModel`
