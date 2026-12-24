# finance/InvoiceLineItemModel
type: object | 2 ops

## Fields
- date (string(date), req) - The date on which this item or service is delivered
- description (string, req) [len 1..] - The description of the item or service
- price ([MonetaryValueModel](MonetaryValueModel.md), req)
- vatType (string, null) enum: Null|VeryReduced|Reduced|Normal|Without|Special|Special1|Special2|ReducedCovid19|NormalCovid19|Mixed - The applied VAT type.
- vatPercent (number(double), null) - The applied VAT percent
- isNoShowFee (boolean, req) - Whether this line item represents a no-show fee
- includedLineItems (array<[IncludedLineItemModel](IncludedLineItemModel.md)>, null) - Items which are included in the package, if there are any
- guest (string, null) - Guest who the service has been provided to. Is defined only when the invoice has charges from multiple folios with different guests.
- quantity (integer(int32), null) - The count of services provided

Nested in: [InvoiceLineItemsModel](InvoiceLineItemsModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses finance/InvoiceLineItemModel`
