# POST /booking/v1/payment-accounts/by-link
BookingPayment-accountsBy-linkPost | service: booking | tag: PaymentAccount | kind: write
Summary: Creates a link to a payment form that allows guests to complete the payment account
Auth: oauth2, any of scopes: payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreatePaymentLinkPaymentAccountRequest](../../schemas/booking/CreatePaymentLinkPaymentAccountRequest.md)
- target ([PaymentAccountTargetModel](../../schemas/booking/PaymentAccountTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Payment account target type
  - id (string, req) - Booking or reservation id
- propertyId (string, req) - The id of the property which configuration (e.g. currency) is used to create payment account. For reservation payment accounts should match the reservation property.
- expiresAt (string(date-time), req) - The date that the link expires
- countryCode (string, req) - The payer's country code
- description (string, null) [len ..280] - Payment account description. It will be shown on the payment form of the link
- payerEmail (string, null) - The email address of the payer or cardholder. It can be used to verify the identity of the payer and allow to catch a fraudulent usage of the payment account if the email address does not match the one on file at the bank
- returnUrl (string, null) [len ..8000, pattern ^https?:\/\/[^\s/$.?#].[^\s]*$] - Website URL used for redirection after payment is completed using the payment link.

## Responses
201 Created -> [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) [headers: Location]
- id (string, req) - Created payment account id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreatePaymentLinkPaymentAccountRequest](../../schemas/booking/CreatePaymentLinkPaymentAccountRequest.md), [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) ; also used by: PaymentAccountCreatedModel: [BookingPayment-accountsBy-authorizationPost](BookingPayment-accountsBy-authorizationPost.md), [BookingPayment-accountsBy-stored-payment-methodPost](BookingPayment-accountsBy-stored-payment-methodPost.md), [BookingPayment-accountsBy-terminalPost](BookingPayment-accountsBy-terminalPost.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [BookingPayment-account-actionsByPaymentAccountIdCancelPut](BookingPayment-account-actionsByPaymentAccountIdCancelPut.md), [BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut](BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut.md), [BookingPayment-accountsByIdGet](BookingPayment-accountsByIdGet.md)
