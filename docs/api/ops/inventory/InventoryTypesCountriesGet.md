# GET /inventory/v1/types/countries
InventoryTypesCountriesGet | service: inventory | tag: Types | kind: read
Summary: Returns a list of supported countries.
Returns a list of ISO country codes that could be used to create properties.
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: core.types.read

## Responses
200 Success. -> [CountryListModel](../../schemas/inventory/CountryListModel.md)
- countryCodes (array<string>, req) - List of ISO country codes.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountryListModel](../../schemas/inventory/CountryListModel.md)
