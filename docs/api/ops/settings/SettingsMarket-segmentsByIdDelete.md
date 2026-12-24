# DELETE /settings/v1/market-segments/{id}
SettingsMarket-segmentsByIdDelete | service: settings | tag: MarketSegment | kind: destructive
Summary: Delete a market segment.
Use this call to delete a market segment.
Auth: oauth2, any of scopes: setup.manage, admin | fine-grained permission: core.market_segments.delete

## Parameters
- id (path, string, req) - The id of the market segment.

## Responses
204 Deletion of the market segment was successful.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [SettingsMarket-segmentsGet](SettingsMarket-segmentsGet.md), [SettingsMarket-segmentsPost](SettingsMarket-segmentsPost.md)
