# rateplan/CreateCompanyModel
type: object | 1 op

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the company
- propertyId (string, req) - The ID of the property
- name (string, req) [len 1..] - The name of the company
- invoicingEmail (string, null) - The email address for invoicing purposes
- phone (string, null) - The company's phone
- taxId (string, null) - The tax ID of the company
- additionalTaxId (string, null) - The additional tax ID of the company (e.g. SIRET in France, Codice Destinatario in Italy, SST in Malaysia)
- additionalTaxId2 (string, null) - The additional tax ID of the company (e.g. Codice Fiscale in Italy, BRN in Malaysia)
- invoiceNetworkIdentity ([InvoiceNetworkIdentityModel](InvoiceNetworkIdentityModel.md))
- address ([AddressModel](AddressModel.md), req)
- canCheckOutOnAr (boolean, req) - Whether or not the company is allowed to check out on AR / invoice
- ratePlans (array<[CreateRatePlanCompanyModel](CreateRatePlanCompanyModel.md)>, null) - Rate plans that can be booked by this company

Used by (request): [RateplanCompaniesPost](../../ops/rateplan/RateplanCompaniesPost.md)
