# POST /booking/v1/payment-accounts/by-terminal
BookingPayment-accountsBy-terminalPost | service: booking | tag: PaymentAccount | kind: write
Summary: Creates payment account by using the terminal
Auth: oauth2, any of scopes: payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateTerminalPaymentAccountRequest](../../schemas/booking/CreateTerminalPaymentAccountRequest.md)
- target ([PaymentAccountTargetModel](../../schemas/booking/PaymentAccountTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Payment account target type
  - id (string, req) - Booking or reservation id
- propertyId (string, req) - The id of the property which configuration (e.g. currency) is used to create payment account. For reservation payment accounts should match the reservation property.
- terminalId (string, req) [len 1..] - Terminal to be used for the payment account

## Responses
201 Created -> [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) [headers: Location]
- id (string, req) - Created payment account id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateTerminalPaymentAccountRequest](../../schemas/booking/CreateTerminalPaymentAccountRequest.md), [PaymentAccountCreatedModel](../../schemas/booking/PaymentAccountCreatedModel.md) ; also used by: PaymentAccountCreatedModel: [BookingPayment-accountsBy-authorizationPost](BookingPayment-accountsBy-authorizationPost.md), [BookingPayment-accountsBy-linkPost](BookingPayment-accountsBy-linkPost.md), [BookingPayment-accountsBy-stored-payment-methodPost](BookingPayment-accountsBy-stored-payment-methodPost.md) ; needs: body.propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md); body.terminalId <- [FinanceFoliosByIdGet](../finance/FinanceFoliosByIdGet.md)
