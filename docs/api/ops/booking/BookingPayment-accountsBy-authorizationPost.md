# POST /booking/v1/payment-accounts/by-authorization
BookingPayment-accountsBy-authorizationPost | service: booking | tag: PaymentAccount | kind: write
Summary: Creates payment account based on an existing authorization created prior externally with the Payment Service Provider
Auth: oauth2, any of scopes: payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateAuthorizationPaymentAccountRequest](../../schemas/booking/CreateAuthorizationPaymentAccountRequest.md)
- target ([PaymentAccountTargetModel](../../schemas/booking/PaymentAccountTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Payment account target type
  - id (string, req) - Booking or reservation id
- transactionReference (string, req) [len 1..] - Reference to the original authorization transaction

## Responses
201 Created -> [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) [headers: Location]
- id (string, req) - Created payment account id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateAuthorizationPaymentAccountRequest](../../schemas/booking/CreateAuthorizationPaymentAccountRequest.md), [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) ; also used by: PaymentAccountCreatedModel: [BookingPayment-accountsBy-linkPost](BookingPayment-accountsBy-linkPost.md), [BookingPayment-accountsBy-stored-payment-methodPost](BookingPayment-accountsBy-stored-payment-methodPost.md), [BookingPayment-accountsBy-terminalPost](BookingPayment-accountsBy-terminalPost.md) ; feeds: [BookingPayment-account-actionsByPaymentAccountIdCancelPut](BookingPayment-account-actionsByPaymentAccountIdCancelPut.md), [BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut](BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut.md), [BookingPayment-accountsByIdGet](BookingPayment-accountsByIdGet.md)
