# booking/PriceModel
type: object | 1 op

## Fields
- grossAmount (number(double), req) - Price including all included services and VAT - DEPRECATED: This field will be removed soon, use BeforeTax + Taxes.Tax instead
- beforeTax (number(double), req) - Price including all included services without VAT or any other taxes like city tax
- afterTax (number(double), req) - Price including all included services, VAT and any other taxes like city tax
- taxes ([TaxesModel](TaxesModel.md), req)
- currency (string, req) - The currency for all prices and tax details

Example: {"afterTax":101.71,"beforeTax":91.57,"currency":"USD","grossAmount":100,"taxes":{"cityTax":1.71,"tax":8.43}}

Nested in: [PerOccupancyPriceItemModel](PerOccupancyPriceItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/PriceModel`
