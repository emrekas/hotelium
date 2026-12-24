# webhook/CreateSubscriptionResponseModel
type: object | 1 op
The reason behind this model which is basically the same old SubscriptionCreatedResponseModel is that in the old implementation of notifications, the Id property was called SubscriptionId, and in order to keep consistency with the Apaleo environment the property should be called Id for the new implementation of webhooks.

## Fields
- id (string(uuid))

Used by (response): [SubscriptionsPost](../../ops/webhook/SubscriptionsPost.md)
