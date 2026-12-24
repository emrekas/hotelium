# logs/ReservationValidationMessageChangeModel
type: object | 1 op

## Fields
- category (string, req) enum: OfferNotAvailable|AutoUnitAssignment|GuestLoyalty - The message category
- code (string, req) enum: UnitGroupFullyBooked|UnitGroupCapacityExceeded|RatePlanRestrictionsViolated|RatePlanSurchargesNotSet|RateRestrictionsViolated|RatePlanChannelNotSet|RatesNotSet|BlockFullyBooked|UnitMoved|IncludedServicesAmountExceededRateAmount|RatePlanCompanyRestrictionsViolated|ServiceFullyBooked|RateDoesNotSatifyHurdles|LoyaltyMembershipNotRecognized - The message code
- message (string, req) [len 1..] - The message description

Nested in: [ReservationAddedChangeModel](ReservationAddedChangeModel.md), [ReservationChangeModel](ReservationChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationValidationMessageChangeModel`
