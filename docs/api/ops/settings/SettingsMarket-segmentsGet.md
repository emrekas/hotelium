# GET /settings/v1/market-segments
SettingsMarket-segmentsGet | service: settings | tag: MarketSegment | kind: read
Summary: Returns a list of all market segments, filtered by the specified parameters.
Auth: oauth2, any of scopes: setup.read, setup.manage, admin | fine-grained permission: core.market_segments.read

## Parameters
- propertyIds (query, array<string>, opt) - Return market segments with any of the specified property ids
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.

## Responses
200 Return market segments. -> [MarketSegmentListModel](../../schemas/settings/MarketSegmentListModel.md)
- marketSegments (array<[MarketSegmentModel](../../schemas/settings/MarketSegmentModel.md)>, req) - List of market segments
  - id (string, req) [len 1..] - The id of the market segment
  - code (string, req) [len 1..] - The code of the market segment
  - name (string, req) [len 1..] - The name of the market segment
  - description (string, null) - The description of the market segment
  - propertyIds (array<string>, null) - The list of property ids this market segment belongs to
- count (integer(int64), req) - Total count of items
204 No market segments could be found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [MarketSegmentListModel](../../schemas/settings/MarketSegmentListModel.md) ; feeds: [SettingsMarket-segmentsByIdDelete](SettingsMarket-segmentsByIdDelete.md), [SettingsMarket-segmentsByIdGet](SettingsMarket-segmentsByIdGet.md), [SettingsMarket-segmentsByIdHead](SettingsMarket-segmentsByIdHead.md), [SettingsMarket-segmentsByIdPatch](SettingsMarket-segmentsByIdPatch.md)
