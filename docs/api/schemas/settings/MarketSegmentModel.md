# settings/MarketSegmentModel
type: object | 2 ops

## Fields
- id (string, req) [len 1..] - The id of the market segment
- code (string, req) [len 1..] - The code of the market segment
- name (string, req) [len 1..] - The name of the market segment
- description (string, null) - The description of the market segment
- propertyIds (array<string>, null) - The list of property ids this market segment belongs to

Example: {"code":"BUSR","description":"Social groups (Weddings etc.)","id":"BUSR","name":"Business Groups","propertyIds":["MUC","BER"]}

Used by (response): [SettingsMarket-segmentsByIdGet](../../ops/settings/SettingsMarket-segmentsByIdGet.md)
Nested in: [MarketSegmentListModel](MarketSegmentListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses settings/MarketSegmentModel`
