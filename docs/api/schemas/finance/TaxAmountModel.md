# finance/TaxAmountModel
type: object | 1 op

## Fields
- type (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The VAT type
- percent (number(double), req) - The currently valid percent to calculate the VAT
- amount (number(double), req) - The tax amount

Nested in: [ExportGrossTransactionItemModel](ExportGrossTransactionItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses finance/TaxAmountModel`
