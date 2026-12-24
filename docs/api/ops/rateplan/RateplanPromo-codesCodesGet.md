# GET /rateplan/v1/promo-codes/codes
RateplanPromo-codesCodesGet | service: rateplan | tag: PromoCodes | kind: read
Summary: Returns a list of promo codes.
Returns all existing promo codes that match given criteria.
Auth: oauth2, any of scopes: rateplans.read-corporate, admin | fine-grained permission: core.promo_codes.read

## Parameters
- propertyId (query, string, opt) - Return codes for a specific property
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 A collection of promo codes. -> [PromoCodeListModel](../../schemas/rateplan/PromoCodeListModel.md)
- promoCodes (array<[PromoCodeModel](../../schemas/rateplan/PromoCodeModel.md)>, req) - List of existing promo codes
  - code (string, req) - The code of special rate or discount or agreement between the hotel and an organization
  - relatedRateplanIds (array<string>, req) - All rate plan IDs having this code
- count (integer(int64), req) - Total count of items
204 No codes found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PromoCodeListModel](../../schemas/rateplan/PromoCodeListModel.md)
