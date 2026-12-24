# GET /settings/v1/market-segments/{id}
SettingsMarket-segmentsByIdGet | service: settings | tag: MarketSegment | kind: read
Summary: Get a market segment.
Get a market segment by id.
Auth: oauth2, any of scopes: setup.read, setup.manage, admin | fine-grained permission: core.market_segments.read

## Parameters
- id (path, string, req) - The id of the market segment.

## Responses
200 Return market segment. -> [MarketSegmentModel](../../schemas/settings/MarketSegmentModel.md)
- id (string, req) [len 1..] - The id of the market segment
- code (string, req) [len 1..] - The code of the market segment
- name (string, req) [len 1..] - The name of the market segment
- description (string, null) - The description of the market segment
- propertyIds (array<string>, null) - The list of property ids this market segment belongs to

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [MarketSegmentModel](../../schemas/settings/MarketSegmentModel.md) ; needs: id <- [SettingsMarket-segmentsGet](SettingsMarket-segmentsGet.md), [SettingsMarket-segmentsPost](SettingsMarket-segmentsPost.md)
