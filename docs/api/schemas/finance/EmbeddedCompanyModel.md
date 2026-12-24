# finance/EmbeddedCompanyModel
type: object | 5 ops

## Fields
- id (string, req) - The company ID
- code (string, null) - The code of the company
- name (string, null) - The name of the company
- canCheckOutOnAr (boolean, null) - Whether or not the company can check out on AR

Nested in: [FolioItemModel](FolioItemModel.md), [FolioModel](FolioModel.md), [InvoiceItemModel](InvoiceItemModel.md), [InvoiceModel](InvoiceModel.md), [PreviewInvoiceModel](PreviewInvoiceModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses finance/EmbeddedCompanyModel`
