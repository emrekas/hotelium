# rateplan/PromoCodeListModel
type: object | 1 op

## Fields
- promoCodes (array<[PromoCodeModel](PromoCodeModel.md)>, req) - List of existing promo codes
- count (integer(int64), req) - Total count of items

Example: {"count":5,"promoCodes":[{"code":"APALEO","relatedRateplanIds":["BER-APALEO_FREE-SGL","BER-APALEO_FREE-DBL","MUC-APALEO_KING-SUITE"]}]}

Used by (response): [RateplanPromo-codesCodesGet](../../ops/rateplan/RateplanPromo-codesCodesGet.md)
