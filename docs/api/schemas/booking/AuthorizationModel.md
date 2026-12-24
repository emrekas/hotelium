# booking/AuthorizationModel
type: object | 2 ops

## Fields
- id (string, req) - Authorization id
- target ([AuthorizationTargetModel](AuthorizationTargetModel.md), req)
- created (string(date-time), req) - Date of creation
- updated (string(date-time), req) - Date of last modification
- externalReference ([ExternalAuthorizationReferenceModel](ExternalAuthorizationReferenceModel.md))
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)
- remainingBalance ([MonetaryValueModel](MonetaryValueModel.md))
- status (string, req) enum: Pending|Success|Failure|Canceled|Expired|RefreshPending - Status of the authorization
- failureReason (string, null) - Human-readable failure reason
- payerInteraction (string, req) enum: Terminal|PaymentAccount|Authorization|PaymentLink - Payer interaction of the authorization
- expiresAt (string(date-time), null) - The date and time the authorization expires
- paymentLinkUrl (string, null) - The URL to the payment link when authorization is created by payment link
- actions (array<[ActionModel[AuthorizationAction,NotAllowedAuthorizationActionReason]](ActionModel_AuthorizationAction_NotAllowedAuthorizationActionReason.md)>, null) - The list of actions for authorization

Used by (response): [BookingAuthorizationsByIdGet](../../ops/booking/BookingAuthorizationsByIdGet.md)
Nested in: [AuthorizationListModel](AuthorizationListModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/AuthorizationModel`
