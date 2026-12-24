# webhook/SubscriptionResponseModel
type: object | 2 ops

## Fields
- id (string(uuid), req)
- topics (array<string>, null) enum: Reservation|Folio|Invoice|RatePlan|Group|Block|Unit|NightAudit|Fiscalization|Booking|Company|UnitGroup|Maintenance|Account|Property|CityTax|Service|UnitAttributeDefinition|PaymentTransaction|Schedule|Application
- events (array<string>, null)
- endpointUrl (string(uri), req)
- created (string(date-time), req)
- propertyIds (array<string>, null)

Used by (response): [SubscriptionsByIdGet](../../ops/webhook/SubscriptionsByIdGet.md), [SubscriptionsGet](../../ops/webhook/SubscriptionsGet.md)
