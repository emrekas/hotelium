# booking/CreatePaymentLinkPaymentAccountRequest
type: object | 1 op

## Fields
- target ([PaymentAccountTargetModel](PaymentAccountTargetModel.md), req)
- propertyId (string, req) - The id of the property which configuration (e.g. currency) is used to create payment account. For reservation payment accounts should match the reservation property.
- expiresAt (string(date-time), req) - The date that the link expires
- countryCode (string, req) - The payer's country code
- description (string, null) [len ..280] - Payment account description. It will be shown on the payment form of the link
- payerEmail (string, null) - The email address of the payer or cardholder. It can be used to verify the identity of the payer and allow to catch a fraudulent usage of the payment account if the email address does not match the one on file at the bank
- returnUrl (string, null) [len ..8000, pattern ^https?:\/\/[^\s/$.?#].[^\s]*$] - Website URL used for redirection after payment is completed using the payment link.

Example: {"countryCode":"DE","description":"Payment information for the booking","expiresAt":"2026-11-19T11:46:51.692236Z","payerEmail":"user@email.com","propertyId":"MUC","returnUrl":"https://example.com/return","target":{"id":"KYKXKLWL","type":"Booking"}}

Used by (request): [BookingPayment-accountsBy-linkPost](../../ops/booking/BookingPayment-accountsBy-linkPost.md)
