# rateplan/CompanyModel
type: object | 2 ops

## Fields
- id (string, req) - The ID of this company
- code (string, req) - The code for the company
- propertyId (string, req) - The ID of the property
- name (string, req) [len 1..] - The name of the company
- invoicingEmail (string, null) - The email address for invoicing purposes
- phone (string, null) - The company's phone number
- taxId (string, null) - The tax ID of the company
- additionalTaxId (string, null) - The additional tax ID of the company (e.g. SIRET in France, Codice Destinatario in Italy, SST in Malaysia)
- additionalTaxId2 (string, null) - The additional tax ID of the company (e.g. Codice Fiscale in Italy, BRN in Malaysia)
- invoiceNetworkIdentity ([InvoiceNetworkIdentityModel](InvoiceNetworkIdentityModel.md))
- address ([CompanyAddressModel](CompanyAddressModel.md), req)
- canCheckOutOnAr (boolean, req) - Whether or not the company is allowed to check out on AR / invoice
- ratePlans (array<[RatePlanCompanyModel](RatePlanCompanyModel.md)>, null) - Rate plans that can be booked by this company

Used by (response): [RateplanCompaniesByIdGet](../../ops/rateplan/RateplanCompaniesByIdGet.md)
Nested in: [CompanyListModel](CompanyListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses rateplan/CompanyModel`
