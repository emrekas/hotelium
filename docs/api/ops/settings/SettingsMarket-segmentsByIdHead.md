# HEAD /settings/v1/market-segments/{id}
SettingsMarket-segmentsByIdHead | service: settings | tag: MarketSegment | kind: read
Summary: Check if a market segment exists.
Check if a market segment exists by id.
Auth: oauth2, any of scopes: setup.read, setup.manage, admin | fine-grained permission: core.market_segments.read

## Parameters
- id (path, string, req) - The id of the market segment.

## Responses
200 The market segment exists.

## Errors
standard: 400 401 403 404 499 500 503 (see ../../errors.md)

Related: needs: id <- [SettingsMarket-segmentsGet](SettingsMarket-segmentsGet.md), [SettingsMarket-segmentsPost](SettingsMarket-segmentsPost.md)
