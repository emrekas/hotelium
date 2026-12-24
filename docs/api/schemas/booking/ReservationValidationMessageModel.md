# booking/ReservationValidationMessageModel
type: object | 2 ops

## Fields
- category (string, req) enum: OfferNotAvailable|AutoUnitAssignment|GuestLoyalty - The message category
- code (string, req) enum: UnitGroupFullyBooked|UnitGroupCapacityExceeded|RatePlanRestrictionsViolated|RatePlanSurchargesNotSet|RateRestrictionsViolated|RatePlanChannelNotSet|RatesNotSet|BlockFullyBooked|UnitMoved|IncludedServicesAmountExceededRateAmount|RatePlanCompanyRestrictionsViolated|ServiceFullyBooked|RateDoesNotSatifyHurdles|LoyaltyMembershipNotRecognized - The message Code
- message (string, req) [len 1..] - The message description

Nested in: [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/ReservationValidationMessageModel`
