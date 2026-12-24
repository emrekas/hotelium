# PUT /booking/v1/payment-account-actions/{paymentAccountId}/expire-payment-link
BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut | service: booking | tag: PaymentAccountActions | kind: write
Summary: Expires the pending payment link with the payment provider and updates the status to Expired
Auth: oauth2, any of scopes: payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.expire_payment_link

## Parameters
- paymentAccountId (path, string, req) - The identifier of the payment account with the payment link to expire

## Responses
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: paymentAccountId <- [BookingPayment-accountsBy-authorizationPost](BookingPayment-accountsBy-authorizationPost.md), [BookingPayment-accountsBy-linkPost](BookingPayment-accountsBy-linkPost.md), [BookingPayment-accountsBy-stored-payment-methodPost](BookingPayment-accountsBy-stored-payment-methodPost.md)
