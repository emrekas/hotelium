# GET /booking/v1/payment-accounts
BookingPayment-accountsGet | service: booking | tag: PaymentAccount | kind: read
Summary: Returns a list of payment accounts based on the query parameters
Auth: oauth2, any of scopes: payment-accounts.read, payment-accounts.manage, admin | fine-grained permission: core.payment_accounts.read

## Parameters
- paymentAccountIds (query, array<string>, opt) - Filter result by requested payment account Ids
- propertyIds (query, array<string>, opt) - Filter result by requested properties
- bookingIds (query, array<string>, opt) - Filter result by requested booking ids. Returns payment accounts that are related to the specified booking or booking reservations. Use in combination with the Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.TargetTypes to get payment accounts related only to bookings or to reservations.
- reservationIds (query, array<string>, opt) - Filter result by requested reservation ids
- payerInteractions (query, array<string>, opt) enum: PciToken|Terminal|Authorization|PaymentLink - Filter result by payment account payer interactions
- status (query, array<string>, opt) enum: Pending|Success|Failure|Canceled|Expired - Filter result by payment account status
- targetTypes (query, array<string>, opt) enum: Booking|Reservation - Filter by target types
- dateField (query, string, opt) enum: Creation|Modification - Filter result by date and time attributes of payment account. Use in combination with the Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.From and Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.To attributes. All filters will check if the date specified by the filter type is between Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.From (included) and Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.To (excluded).
- from (query, string(date-time), opt) - The start of the time interval. When filtering by Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.DateField, at least one of Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.From and Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.To has to be specified
- to (query, string(date-time), opt) - The end of the time interval, must be larger than Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.From. When filtering by Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.DateField, at least one of Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.From and Apaleo.Api.Modules.Booking.Models.PaymentAccountV2.PaymentAccountV2ListRequest.To has to be specified
- paymentLinkUrls (query, array<string>, opt) - Filter by payment link urls
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- sort (query, array<string>, opt) enum: created:asc|created:desc|updated:asc|updated:desc|expiresat:asc|expiresat:desc - List of all fields that can be used to sort the results. Possible values are: created:asc, created:desc, updated:asc, updated:desc, expiresat:asc, expiresat:desc. All other values will be silently ignored.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Successfully returned payment account list -> [PaymentAccountV2ListModel](../../schemas/booking/PaymentAccountV2ListModel.md)
- paymentAccounts (array<[PaymentAccountV2Model](../../schemas/booking/PaymentAccountV2Model.md)>, req) - List of payment accounts
  - id (string, req) - Payment account id
  - target ([PaymentAccountTargetModel](../../schemas/booking/PaymentAccountTargetModel.md), req)
  - created (string(date-time), req) - Date of creation
  - updated (string(date-time), req) - Date of last modification
  - externalReference ([ExternalPaymentAccountReferenceModel](../../schemas/booking/ExternalPaymentAccountReferenceModel.md))
  - status (string, req) enum: Pending|Success|Failure|Canceled|Expired - Status of the payment account
  - failureReason (string, null) - Human-readable failure reason
  - payerInteraction (string, req) enum: PciToken|Terminal|Authorization|PaymentLink - Payer interaction of the payment account
  - paymentLink ([PaymentAccountPaymentLinkModel](../../schemas/booking/PaymentAccountPaymentLinkModel.md))
  - accountDetails ([PaymentAccountDetailsModel](../../schemas/booking/PaymentAccountDetailsModel.md))
  - isVirtual (boolean) - Indicates if the payment account is a virtual credit card. If not specified it defaults to 'false'
  - actions (array<[ActionModel[PaymentAccountAction,NotAllowedPaymentAccountActionReason]](../../schemas/booking/ActionModel_PaymentAccountAction_NotAllowedPaymentAccountActionReason.md)>, null) - The list of actions for payment account
- count (integer(int64), req) - Total count of items
204 No payment accounts found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PaymentAccountV2ListModel](../../schemas/booking/PaymentAccountV2ListModel.md)
