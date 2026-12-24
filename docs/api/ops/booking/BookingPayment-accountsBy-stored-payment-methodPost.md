# POST /booking/v1/payment-accounts/by-stored-payment-method
BookingPayment-accountsBy-stored-payment-methodPost | service: booking | tag: PaymentAccount | kind: write
Summary: Creates payment account based on an existing authorization created prior externally with the Payment Service Provider
Auth: oauth2, any of scopes: payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateStoredPaymentMethodAuthorizationPaymentAccountRequest](../../schemas/booking/CreateStoredPaymentMethodAuthorizationPaymentAccountRequest.md)
- target ([PaymentAccountTargetModel](../../schemas/booking/PaymentAccountTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Payment account target type
  - id (string, req) - Booking or reservation id
- payerReference (string, req) [len 1..] - Reference to uniquely identify the payer
- storedPaymentMethodId (string, req) [len 1..] - Reference to uniquely identify the stored recurring authorization, or LATEST to use the latest stored payment method for the given payerReference
- isVirtual (boolean) - Indicates if the payment account is a virtual credit card
- accountDetails ([PaymentAccountDetailsModel](../../schemas/booking/PaymentAccountDetailsModel.md))
  - accountNumber (string, null) [len ..4] - The last 4 characters of the card or account number
  - accountHolder (string, null) - The account or card holder
  - expiryMonth (string, null) - The credit card's expiration month
  - expiryYear (string, null) - The credit card's expiration year
  - paymentMethod (string, null) - The payment method (e.g. visa)
  - payerEmail (string(email), null) - The email address of the shopper / customer

## Responses
201 Created -> [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) [headers: Location]
- id (string, req) - Created payment account id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateStoredPaymentMethodAuthorizationPaymentAccountRequest](../../schemas/booking/CreateStoredPaymentMethodAuthorizationPaymentAccountRequest.md), [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) ; also used by: PaymentAccountCreatedModel: [BookingPayment-accountsBy-authorizationPost](BookingPayment-accountsBy-authorizationPost.md), [BookingPayment-accountsBy-linkPost](BookingPayment-accountsBy-linkPost.md), [BookingPayment-accountsBy-terminalPost](BookingPayment-accountsBy-terminalPost.md) ; feeds: [BookingPayment-account-actionsByPaymentAccountIdCancelPut](BookingPayment-account-actionsByPaymentAccountIdCancelPut.md), [BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut](BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut.md), [BookingPayment-accountsByIdGet](BookingPayment-accountsByIdGet.md)
