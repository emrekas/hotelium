# booking/TaxesModel
type: object | 1 op

## Fields
- tax (number(double), req) - The amount of taxes: VAT or sales taxes depending on the country of the property, and taxes on services included in the rate
- cityTax (number(double), req) - The amount of City Tax including VAT

Nested in: [PriceModel](PriceModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/TaxesModel`
