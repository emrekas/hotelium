# GET /booking/v1/types/{type}/allowed-values
BookingTypesByTypeAllowed-valuesGet | service: booking | tag: Types | kind: read
Summary: Returns a list of values that a field of the specified type can take in the specified country.
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: core.booking_types.read

## Parameters
- type (path, string, req) enum: Gender|IdentificationType - The type to provide allowed values for
- countryCode (query, string, req) - The code of the country in which the property is located in ISO 3166-1 alpha-2 format.
- textSearch (query, string, opt) - Filter the result by the provided free text. If specified, only values that contain one of the provided values will be returned.
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- sort (query, array<string>, opt) enum: value:asc|value:desc - List of all fields that can be used to sort the results. Possible values are: value:asc, value:desc. All other values will be silently ignored.

## Responses
200 Returns values matching your criteria. -> [AllowedValueListModel](../../schemas/booking/AllowedValueListModel.md)
- allowedValues (array<string>, req) - List of allowed values
- count (integer(int64), req) - Total count of items
204 There are no values matching your criteria.

## Errors
standard: 400 401 403 422 499 500 503 (see ../../errors.md)
custom: 404 There are no distinct values for this type. This means that any value is allowed.

Related: schemas: [AllowedValueListModel](../../schemas/booking/AllowedValueListModel.md)
