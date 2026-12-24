# GET /rateplan/v1/corporate-codes/codes
RateplanCorporate-codesCodesGet | service: rateplan | tag: CorporateCodes | kind: read
Summary: Returns a list of corporate codes.
Returns all existing corporate codes that match given criteria.
Auth: oauth2, any of scopes: rateplans.read-corporate, admin | fine-grained permission: core.corporate_codes.read

## Parameters
- propertyId (query, string, opt) - Return codes for a specific property
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 A collection of corporate codes. -> [CorporateCodeListModel](../../schemas/rateplan/CorporateCodeListModel.md)
- corporateCodes (array<[CorporateCodeModel](../../schemas/rateplan/CorporateCodeModel.md)>, req) - List of existing corporate codes
  - code (string, req) - The corporate rate code
  - companyId (string, req) - The company ID
  - companyCode (string, req) - The company code
  - companyName (string, req) [len 1..] - The company name
  - ratePlanId (string, req) - The rate plan ID
- count (integer(int64), req) - Total count of items
204 No codes found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CorporateCodeListModel](../../schemas/rateplan/CorporateCodeListModel.md)
