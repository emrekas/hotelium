# POST /settings/v1/market-segments
SettingsMarket-segmentsPost | service: settings | tag: MarketSegment | kind: write
Summary: Create a market segment
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.market_segments.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateMarketSegmentModel](../../schemas/settings/CreateMarketSegmentModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code of the market segment
- name (string, req) [len 1..] - The name of the market segment
- description (string, null) - The description of the market segment
- propertyIds (array<string>, null) - The list of property ids this market segment belongs to

## Responses
201 Market segment successfully created. -> [MarketSegmentCreatedModel](../../schemas/settings/MarketSegmentCreatedModel.md) [headers: Location]
- id (string, req) - The market segment ID

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateMarketSegmentModel](../../schemas/settings/CreateMarketSegmentModel.md), [MarketSegmentCreatedModel](../../schemas/settings/MarketSegmentCreatedModel.md) ; feeds: [SettingsMarket-segmentsByIdDelete](SettingsMarket-segmentsByIdDelete.md), [SettingsMarket-segmentsByIdGet](SettingsMarket-segmentsByIdGet.md), [SettingsMarket-segmentsByIdHead](SettingsMarket-segmentsByIdHead.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md)
