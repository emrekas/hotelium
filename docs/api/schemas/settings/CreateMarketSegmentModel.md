# settings/CreateMarketSegmentModel
type: object | 1 op

## Fields
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code of the market segment
- name (string, req) [len 1..] - The name of the market segment
- description (string, null) - The description of the market segment
- propertyIds (array<string>, null) - The list of property ids this market segment belongs to

Example: {"code":"BUSR","description":"Social groups (Weddings etc.)","name":"Business Groups","propertyIds":["MUC","BER"]}

Used by (request): [SettingsMarket-segmentsPost](../../ops/settings/SettingsMarket-segmentsPost.md)
