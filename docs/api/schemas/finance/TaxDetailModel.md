# finance/TaxDetailModel
type: object | 2 ops

## Fields
- vatType (string, req) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed
- vatPercent (number(double), req)
- net ([MonetaryValueModel](MonetaryValueModel.md), req)
- tax ([MonetaryValueModel](MonetaryValueModel.md), req)

Nested in: [InvoiceModel](InvoiceModel.md), [PreviewInvoiceModel](PreviewInvoiceModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/TaxDetailModel`
