# webhook/ReplaceSubscriptionModel
type: object | 1 op

## Fields
- endpointUrl (string, req) [len 1..] - Endpoint to which notifications will be sent to
- topics (array<string>, null) enum: Reservation|Folio|Invoice|RatePlan|Group|Block|Unit|NightAudit|Fiscalization|Booking|Company|UnitGroup|Maintenance|Account|Property|CityTax|Service|UnitAttributeDefinition|PaymentTransaction|Schedule|Application - Subscribe to events from the provided topics
- events (array<string>, null) - Events for which you want to receive notifications
- propertyIds (array<string>, null) - List of Ids for the properties for which the subscription is configured If the list is empty then the webhooks will be delivered for all properties.

Example: {"endpointUrl":"https://www.example.com","events":["booking/created","booking/changed","reservation/*"],"propertyIds":["MUC","BER"]}

Used by (request): [SubscriptionsByIdPut](../../ops/webhook/SubscriptionsByIdPut.md)
