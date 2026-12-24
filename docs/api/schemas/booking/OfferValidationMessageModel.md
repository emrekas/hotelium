# booking/OfferValidationMessageModel
type: object | 5 ops

## Fields
- code (string, req) enum: UnitGroupFullyBooked|UnitGroupCapacityExceeded|RatePlanRestrictionsViolated|RatePlanSurchargesNotSet|RateRestrictionsViolated|RatePlanChannelNotSet|RatesNotSet|BlockFullyBooked|IncludedServicesAmountExceededRateAmount|ServiceFullyBooked|RateDoesNotSatifyHurdles - The message Code
- message (string, req) [len 1..] - The message description

Nested in: [OfferModel](OfferModel.md), [ReservationStayOfferModel](ReservationStayOfferModel.md), [ServiceOfferModel](ServiceOfferModel.md)
Reaches 5 operation(s) through nesting; run `tools/spec uses booking/OfferValidationMessageModel`
