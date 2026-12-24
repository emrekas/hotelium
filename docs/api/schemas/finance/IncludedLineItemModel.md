# finance/IncludedLineItemModel
type: object | 2 ops

## Fields
- description (string, null) - The description of the item or service
- price ([MonetaryValueModel](MonetaryValueModel.md), req)
- vatType (string, null) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The applied VAT type.
- vatPercent (number(double), null) - The applied VAT percent

Nested in: [InvoiceLineItemModel](InvoiceLineItemModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/IncludedLineItemModel`
