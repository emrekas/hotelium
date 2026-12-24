# finance/CompanyInfoModel
type: object | 3 ops

## Fields
- name (string, req) [len 1..] - Name of the company
- taxId (string, null) - Tax or Vat ID of the company
- additionalTaxId (string, null) - The additional tax ID of the company (e.g. SIRET in France, Codice Destinatario in Italy, SST in Malaysia)
- additionalTaxId2 (string, null) - The additional tax ID of the company (e.g. Codice Fiscale in Italy, BRN in Malaysia)
- invoiceNetworkIdentity ([InvoiceNetworkIdentityModel](InvoiceNetworkIdentityModel.md))

Nested in: [FolioDebitorModel](FolioDebitorModel.md)
Reaches 3 operation(s) through nesting; run `tools/spec uses finance/CompanyInfoModel`
