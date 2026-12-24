# settings/DistributionChannelTaxConfigModel
type: object | 2 ops

## Fields
- channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi
- sources (array<string>, null)
- remittanceResponsibility (string, null) enum: Hotel|Ota

Nested in: [CityTaxConfigModel](CityTaxConfigModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses settings/DistributionChannelTaxConfigModel`
