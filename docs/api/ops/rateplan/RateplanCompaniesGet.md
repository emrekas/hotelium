# GET /rateplan/v1/companies
RateplanCompaniesGet | service: rateplan | tag: Company | kind: read
Summary: Get a list of companies
Get the list of companies.
Auth: oauth2, any of scopes: companies.read, companies.manage, admin | fine-grained permission: core.companies.read

## Parameters
- propertyId (query, string, opt) - Filter by the specified property
- ratePlanIds (query, array<string>, opt) - Return companies with any of the specified rate plans
- corporateCodes (query, array<string>, opt) - Return companies that have any of the requested corporate codes.
- textSearch (query, string, opt) - This will filter all companies for the provided free text. Currently it only looks up if the company name contains one of the provided values
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Success. -> [CompanyListModel](../../schemas/rateplan/CompanyListModel.md)
- companies (array<[CompanyModel](../../schemas/rateplan/CompanyModel.md)>, req) - List of companies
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
  - address ([CompanyAddressModel](../../schemas/rateplan/CompanyAddressModel.md), req)
  - canCheckOutOnAr (boolean, req) - Whether or not the company is allowed to check out on AR / invoice
  - ratePlans (array<[RatePlanCompanyModel](../../schemas/rateplan/RatePlanCompanyModel.md)>, null) - Rate plans that can be booked by this company
- count (integer(int64), req) - Total count of items
204 Could not find any companies.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CompanyListModel](../../schemas/rateplan/CompanyListModel.md) ; feeds: [RateplanCompaniesByIdDelete](RateplanCompaniesByIdDelete.md), [RateplanCompaniesByIdGet](RateplanCompaniesByIdGet.md), [RateplanCompaniesByIdPatch](RateplanCompaniesByIdPatch.md)
