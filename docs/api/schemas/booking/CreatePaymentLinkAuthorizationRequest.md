# booking/CreatePaymentLinkAuthorizationRequest
type: object | 1 op

## Fields
- target ([AuthorizationTargetModel](AuthorizationTargetModel.md), req)
- expiresAt (string(date-time), req) - The date that the link expires
- countryCode (string, req) - The payer's country code
- description (string, null) [len ..280] - Authorization description. It will be shown on the payment form of the link
- payerEmail (string, null) - The email address of the payer or cardholder. It can be used to verify the identity of the payer and allow to catch a fraudulent usage of the payment account if the email address does not match the one on file at the bank
- returnUrl (string, null) [len ..8000, pattern ^https?:\/\/[^\s/$.?#].[^\s]*$] - Website URL used for redirection after payment is completed using the payment link.
- amount ([MonetaryValueModel](MonetaryValueModel.md), req)

Example: {"amount":{"amount":150,"currency":"EUR"},"countryCode":"DE","description":"Consumption authorization for the reservation","expiresAt":"2026-11-19T11:46:51.3297542Z","payerEmail":"0chai@hemenal5.space","returnUrl":"https://example.com/return","target":{"id":"KYKXKLWL","propertyId":"MUC","type":"Booking"}}

Used by (request): [BookingAuthorizationsBy-linkPost](../../ops/booking/BookingAuthorizationsBy-linkPost.md)
