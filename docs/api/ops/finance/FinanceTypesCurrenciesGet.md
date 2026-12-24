# GET /finance/v1/types/currencies
FinanceTypesCurrenciesGet | service: finance | tag: Types | kind: read
Summary: Returns a list of all currencies.
Returns a list of all currencies.
Auth: none declared | fine-grained permission: core.types.read

## Responses
200 Success. -> [CurrencyListModel](../../schemas/finance/CurrencyListModel.md)
- isoCurrencies (array<string>, req) - List of ISO currencies.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CurrencyListModel](../../schemas/finance/CurrencyListModel.md)
