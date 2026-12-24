# POST /rateplan/v1/companies
RateplanCompaniesPost | service: rateplan | tag: Company | kind: write
Summary: Create a company
Use this call to create a new company.
Auth: oauth2, any of scopes: companies.create, companies.manage, admin | fine-grained permission: core.companies.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateCompanyModel](../../schemas/rateplan/CreateCompanyModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the company
- propertyId (string, req) - The ID of the property
- name (string, req) [len 1..] - The name of the company
- invoicingEmail (string, null) - The email address for invoicing purposes
- phone (string, null) - The company's phone
- taxId (string, null) - The tax ID of the company
- additionalTaxId (string, null) - The additional tax ID of the company (e.g. SIRET in France, Codice Destinatario in Italy, SST in Malaysia)
- additionalTaxId2 (string, null) - The additional tax ID of the company (e.g. Codice Fiscale in Italy, BRN in Malaysia)
- invoiceNetworkIdentity ([InvoiceNetworkIdentityModel](../../schemas/rateplan/InvoiceNetworkIdentityModel.md))
  - network (string, req) enum: Peppol - The Network through which to send the Invoice e. g. Peppol
  - id (string, req) [len 1..] - The Id of the company at the network. e.g. "0208:123456789"
- address ([AddressModel](../../schemas/rateplan/AddressModel.md), req)
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null)
  - countryCode (string, req)
- canCheckOutOnAr (boolean, req) - Whether or not the company is allowed to check out on AR / invoice
- ratePlans (array<[CreateRatePlanCompanyModel](../../schemas/rateplan/CreateRatePlanCompanyModel.md)>, null) - Rate plans that can be booked by this company
  - id (string, req) - Rate plan ID that is used by this company
  - corporateCode (string, null) - Optional rate plan code that is used by this company. Default is companyCode-ratePlanCode. Same code can be specified for several rate plans in one company. No two companies can have a rate plan with the same code.

## Responses
201 Success. -> [CompanyCreatedModel](../../schemas/rateplan/CompanyCreatedModel.md) [headers: Location]
- id (string, req) - The company ID

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CompanyCreatedModel](../../schemas/rateplan/CompanyCreatedModel.md), [CreateCompanyModel](../../schemas/rateplan/CreateCompanyModel.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [RateplanCompaniesByIdDelete](RateplanCompaniesByIdDelete.md), [RateplanCompaniesByIdGet](RateplanCompaniesByIdGet.md), [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md)
