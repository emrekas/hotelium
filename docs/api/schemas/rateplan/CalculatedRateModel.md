# rateplan/CalculatedRateModel
type: object | 1 op

## Fields
- adults (integer(int32), req) - Number of adults this rate is valid for
- price ([MonetaryValueModel](MonetaryValueModel.md), req)
- includedServicesPrice ([MonetaryValueModel](MonetaryValueModel.md))

Nested in: [RateItemModel](RateItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses rateplan/CalculatedRateModel`
