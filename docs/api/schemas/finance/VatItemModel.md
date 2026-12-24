# finance/VatItemModel
type: object | 6 ops

## Fields
- type (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
- percent (number(double), req) - The currently valid percent to calculate the VAT

Nested in: [SlimFinanceAccountModel](SlimFinanceAccountModel.md), [VatListModel](VatListModel.md)
Reaches 6 operation(s) through nesting; run `tools/spec uses finance/VatItemModel`
