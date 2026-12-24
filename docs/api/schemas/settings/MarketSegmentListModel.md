# settings/MarketSegmentListModel
type: object | 1 op

## Fields
- marketSegments (array<[MarketSegmentModel](MarketSegmentModel.md)>, req) - List of market segments
- count (integer(int64), req) - Total count of items

Example: {"count":2,"marketSegments":[{"code":"BUSR","description":"Social groups (Weddings etc.)","id":"BUSR","name":"Business Groups","propertyIds":["MUC","BER"]},{"code":"BPCK","description":"Backpackers aged 18-30","id":"BPCK","name":"Backpackers","propertyIds":["MUC"]}]}

Used by (response): [SettingsMarket-segmentsGet](../../ops/settings/SettingsMarket-segmentsGet.md)
