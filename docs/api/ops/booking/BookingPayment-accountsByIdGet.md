# GET /booking/v1/payment-accounts/{id}
BookingPayment-accountsByIdGet | service: booking | tag: PaymentAccount | kind: read
Summary: Returns a single payment account by ID
Auth: oauth2, any of scopes: payment-accounts.read, payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.read

## Parameters
- id (path, string, req) - The identifier of the payment account
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Successfully returned payment account -> [PaymentAccountV2Model](../../schemas/booking/PaymentAccountV2Model.md)
- id (string, req) - Payment account id
- target ([PaymentAccountTargetModel](../../schemas/booking/PaymentAccountTargetModel.md), req)
  - type (string, req) enum: Booking|Reservation - Payment account target type
  - id (string, req) - Booking or reservation id
- created (string(date-time), req) - Date of creation
- updated (string(date-time), req) - Date of last modification
- externalReference ([ExternalPaymentAccountReferenceModel](../../schemas/booking/ExternalPaymentAccountReferenceModel.md))
  - paymentTransactionId (string, req) [len 1..] - Identifies the payment authorization in the Payment Transaction API
- status (string, req) enum: Pending|Success|Failure|Canceled|Expired - Status of the payment account
- failureReason (string, null) - Human-readable failure reason
- payerInteraction (string, req) enum: PciToken|Terminal|Authorization|PaymentLink - Payer interaction of the payment account
- paymentLink ([PaymentAccountPaymentLinkModel](../../schemas/booking/PaymentAccountPaymentLinkModel.md))
  - expiresAt (string(date-time)) - The date and time the payment link expires
  - url (string, null) - The URL to the payment link
- accountDetails ([PaymentAccountDetailsModel](../../schemas/booking/PaymentAccountDetailsModel.md))
  - accountNumber (string, null) [len ..4] - The last 4 characters of the card or account number
  - accountHolder (string, null) - The account or card holder
  - expiryMonth (string, null) - The credit card's expiration month
  - expiryYear (string, null) - The credit card's expiration year
  - paymentMethod (string, null) - The payment method (e.g. visa)
  - payerEmail (string(email), null) - The email address of the shopper / customer
- isVirtual (boolean) - Indicates if the payment account is a virtual credit card. If not specified it defaults to 'false'
- actions (array<[ActionModel[PaymentAccountAction,NotAllowedPaymentAccountActionReason]](../../schemas/booking/ActionModel_PaymentAccountAction_NotAllowedPaymentAccountActionReason.md)>, null) - The list of actions for payment account
  - action (string, req) enum: Cancel|ExpirePaymentLink
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedPaymentAccountActionReason]](../../schemas/booking/ActionReasonModel_NotAllowedPaymentAccountActionReason.md)>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PaymentAccountV2Model](../../schemas/booking/PaymentAccountV2Model.md) ; needs: id <- [BookingPayment-accountsBy-authorizationPost](BookingPayment-accountsBy-authorizationPost.md), [BookingPayment-accountsBy-linkPost](BookingPayment-accountsBy-linkPost.md), [BookingPayment-accountsBy-stored-payment-methodPost](BookingPayment-accountsBy-stored-payment-methodPost.md)
