# PUT /booking/v1/payment-account-actions/{paymentAccountId}/cancel
BookingPayment-account-actionsByPaymentAccountIdCancelPut | service: booking | tag: PaymentAccountActions | kind: destructive
Summary: Sets payment account status to Canceled
Auth: oauth2, any of scopes: payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.cancel

## Parameters
- paymentAccountId (path, string, req) - The identifier of the payment account to cancel

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: paymentAccountId <- [BookingPayment-accountsBy-authorizationPost](BookingPayment-accountsBy-authorizationPost.md), [BookingPayment-accountsBy-linkPost](BookingPayment-accountsBy-linkPost.md), [BookingPayment-accountsBy-stored-payment-methodPost](BookingPayment-accountsBy-stored-payment-methodPost.md)
