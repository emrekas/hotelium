# DELETE /rateplan/v1/companies/{id}
RateplanCompaniesByIdDelete | service: rateplan | tag: Company | kind: destructive
Summary: Delete a company
Deletes a company.
Warning: This operation also removes company from all rate plans if not yet used.
The deleted company won't be available in the company VAT report anymore.
Auth: oauth2, any of scopes: companies.manage, admin | fine-grained permission: core.companies.delete

## Parameters
- id (path, string, req) - The ID of the company to delete

## Responses
204 Success

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [RateplanCompaniesGet](RateplanCompaniesGet.md), [RateplanCompaniesPost](RateplanCompaniesPost.md)
