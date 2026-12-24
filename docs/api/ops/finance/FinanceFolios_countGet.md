# GET /finance/v1/folios/$count
FinanceFolios$countGet | service: finance | tag: Folio | kind: read
Summary: Returns number of folios.
Returns number of folios matching the filter criteria.
Auth: oauth2, any of scopes: folios.read, folios.manage, admin | fine-grained permission: core.folios.read

## Parameters
- propertyIds (query, array<string>, opt) - Filter folio list by property IDs
- companyIds (query, array<string>, opt) - Filter folio list by company IDs
- reservationIds (query, array<string>, opt) - Filter folio list by reservation IDs
- bookingIds (query, array<string>, opt) - Filter folio list by booking IDs
- isEmpty (query, boolean, opt) - If set to `true`, only return empty folios (no unmoved [transitory] charges, no unmoved payments, no allowances). If set to `false`, only return non-empty folios
- excludeClosed (query, boolean, opt) - If set to `true`, closed folios are filtered out from the result collection - DEPRECATED: This field will be removed soon. Please use Status=Open instead.
- hasInvoices (query, boolean, opt) - If set to `true`, only folios with invoices are returned. If set to `false`, only folios without invoices are returned. If omitted/`null`, all folios are returned.
- createdFrom (query, string(date-time), opt) - The inclusive start time of the date of creation. Mostly useful for external folios
- createdTo (query, string(date-time), opt) - The exclusive end time of the date of creation. Mostly useful for external folios
- updatedFrom (query, string(date-time), opt) - The inclusive start time of the date of the last update. Mostly useful for external folios
- updatedTo (query, string(date-time), opt) - The exclusive end time of the date of the last update. Mostly useful for external folios
- onlyMain (query, boolean, opt) - If set to `true`, only main folios are returned, otherwise all.
- type (query, string, opt) enum: House|Guest|External|Booking - The type of the folio
- status (query, string, opt) enum: Open|Closed - The status of the folio
- externalFolioCode (query, string, opt) - Allows filtering external folios by code. Useful when you use external folios with custom codes. Specifying this parameter will ignore the Type parameter and treat as if it would be set to "External" instead.
- textSearch (query, string, opt) - This will filter all folios where the provided text is contained in: debitor first name or last name or company name, folio id. The search is case insensitive.
- balanceFilter (query, array<string>, opt) - This will filter reservations based on their balance. You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7

## Responses
200 Success. -> [CountModel](../../schemas/finance/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/finance/CountModel.md)
