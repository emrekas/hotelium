# reports/TaxDetailModel
type: object | 1 op

## Fields
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed
- vatPercent (number(double), req)
- net ([MonetaryValueModel](MonetaryValueModel.md), req)
- tax ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [InvoiceModel](InvoiceModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses reports/TaxDetailModel`
