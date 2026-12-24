# GET /rateplan/v1/companies/{id}
RateplanCompaniesByIdGet | service: rateplan | tag: Company | kind: read
Summary: Get a company
Get a company by ID.
Auth: oauth2, any of scopes: companies.read, companies.manage, admin | fine-grained permission: core.companies.read

## Parameters
- id (path, string, req) - The ID of the company.

## Responses
200 Success. -> [CompanyModel](../../schemas/rateplan/CompanyModel.md)
- id (string, req) - The ID of this company
- code (string, req) - The code for the company
- propertyId (string, req) - The ID of the property
- name (string, req) [len 1..] - The name of the company
- invoicingEmail (string, null) - The email address for invoicing purposes
- phone (string, null) - The company's phone number
- taxId (string, null) - The tax ID of the company
- additionalTaxId (string, null) - The additional tax ID of the company (e.g. SIRET in France, Codice Destinatario in Italy, SST in Malaysia)
- additionalTaxId2 (string, null) - The additional tax ID of the company (e.g. Codice Fiscale in Italy, BRN in Malaysia)
- invoiceNetworkIdentity ([InvoiceNetworkIdentityModel](../../schemas/rateplan/InvoiceNetworkIdentityModel.md))
  - network (string, req) enum: Peppol - The Network through which to send the Invoice e. g. Peppol
  - id (string, req) [len 1..] - The Id of the company at the network. e.g. "0208:123456789"
- address ([CompanyAddressModel](../../schemas/rateplan/CompanyAddressModel.md), req)
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null)
  - countryCode (string, req)
- canCheckOutOnAr (boolean, req) - Whether or not the company is allowed to check out on AR / invoice
- ratePlans (array<[RatePlanCompanyModel](../../schemas/rateplan/RatePlanCompanyModel.md)>, null) - Rate plans that can be booked by this company
  - id (string, req) - Rate plan ID that is used by this company
  - code (string, req) - Rate plan code that is used by this company
  - corporateCode (string, null) - Company rate plan code, identifying the company + rate plan pair. Is used is offers.
  - name (string, req) [len 1..] - The name of the rate plan

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CompanyModel](../../schemas/rateplan/CompanyModel.md) ; needs: id <- [RateplanCompaniesGet](RateplanCompaniesGet.md), [RateplanCompaniesPost](RateplanCompaniesPost.md)
