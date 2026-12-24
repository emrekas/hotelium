# booking/AuthorizationTargetModel
type: object | 6 ops

## Fields
- type (string, req) enum: Booking|Reservation - Authorization target type
- id (string, req) - Booking or reservation id
- propertyId (string, req) - The id of the property the authorization is to be created for. When target is Reservation, the property must be the same the reservation.

Nested in: [AuthorizationModel](AuthorizationModel.md), [CreateAuthorizationRequest](CreateAuthorizationRequest.md), [CreatePaymentAccountAuthorizationRequest](CreatePaymentAccountAuthorizationRequest.md), [CreatePaymentLinkAuthorizationRequest](CreatePaymentLinkAuthorizationRequest.md), [CreateTerminalAuthorizationRequest](CreateTerminalAuthorizationRequest.md)
Reaches 6 operation(s) through nesting; run `tools/spec uses booking/AuthorizationTargetModel`
