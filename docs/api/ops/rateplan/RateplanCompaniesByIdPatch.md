# PATCH /rateplan/v1/companies/{id}
RateplanCompaniesByIdPatch | service: rateplan | tag: Company | kind: write
Summary: Modify a company
Here is the list of operations that are currently allowed:
- Replace name, invoicingEmail, phone, taxId, additionalTaxId, additionalTaxId2, invoiceNetworkIdentity, address, canCheckOutOnAr
- Add, replace and remove rate plans
Auth: oauth2, any of scopes: companies.manage, admin | fine-grained permission: core.companies.modify

## Parameters
- id (path, string, req) - The ID of the company to be modified.

## Request body (required): array<[Operation](../../schemas/rateplan/Operation.md)>
- value (any, null)
- path (string, null)
- op (string, null)
- from (string, null)

## Responses
204 Success

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [Operation](../../schemas/rateplan/Operation.md) ; also used by: Operation: [RateplanCancellation-policiesByIdPatch](RateplanCancellation-policiesByIdPatch.md), [RateplanNo-show-policiesByIdPatch](RateplanNo-show-policiesByIdPatch.md), [RateplanRate-plansPatch](RateplanRate-plansPatch.md), [RateplanRatesPatch](RateplanRatesPatch.md), [RateplanServicesByIdPatch](RateplanServicesByIdPatch.md), +1 more ; needs: id <- [RateplanCompaniesGet](RateplanCompaniesGet.md), [RateplanCompaniesPost](RateplanCompaniesPost.md)
