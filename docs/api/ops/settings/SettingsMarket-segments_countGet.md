# GET /settings/v1/market-segments/$count
SettingsMarket-segments$countGet | service: settings | tag: MarketSegment | kind: read
Summary: Returns number of market segments.
Returns number of market segments.
Auth: oauth2, any of scopes: setup.read, setup.manage, admin | fine-grained permission: core.market_segments.read

## Parameters
- propertyIds (query, array<string>, opt) - Return market segments with any of the specified property ids

## Responses
200 Success -> [CountModel](../../schemas/settings/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/settings/CountModel.md) ; also used by: CountModel: [SettingsSub-accounts$countGet](SettingsSub-accounts_countGet.md)
