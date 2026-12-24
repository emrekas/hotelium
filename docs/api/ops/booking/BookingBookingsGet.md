# GET /booking/v1/bookings
BookingBookingsGet | service: booking | tag: Booking | kind: read
Summary: Returns a list of all bookings, filtered by the specified parameters.
Returns a list of all bookings, filtered by the specified parameters. If no parameters are set, returns the entire list.
Auth: oauth2, any of scopes: reservations.read, reservations.manage, admin | fine-grained permission: core.bookings.read

## Parameters
- reservationId (query, string, opt) - Filter result by reservation id. The result set will contain all bookings having reservations with the specified id
- groupId (query, string, opt) - Filter result by group id. The result set will contain all bookings having groups with the specified id
- bookingIds (query, array<string>, opt) - Filter result by booking id. Returns only the bookings matching the specified ids
- channelCode (query, array<string>, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Filter result by the channel code. The resul set will contain all bookings having reservations with the specified channel code
- externalCode (query, string, opt) - Filter result by the external code. The result set will contain all bookings having reservations with external code starting with provided value
- textSearch (query, string, opt) - This will filter all bookings for the provided free text. Currently it only looks up if either the lastname, firstname, email or company name of the booker contains one of the provided values
- hasActivePaymentAccount (query, boolean, opt) - If set to `true`, returns only the bookings with an active payment account. If set to `false`, returns only the bookings without an active payment account.
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: property|unitGroup|ratePlan|services|reservations - List of all embedded resources that should be expanded in the response. Possible values are: property, unitGroup, ratePlan, services, reservations. All other values will be silently ignored.

## Responses
200 -> [BookingListModel](../../schemas/booking/BookingListModel.md)
- bookings (array<[BookingItemModel](../../schemas/booking/BookingItemModel.md)>, req)
  - id (string, req) - Booking id
  - groupId (string, null) - Group id
  - booker ([BookerModel](../../schemas/booking/BookerModel.md))
  - paymentAccount ([PaymentAccountModel](../../schemas/booking/PaymentAccountModel.md))
  - hasActivePaymentAccount (boolean) - True if the booking has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the booking has an active payment account without having to retrieve the payment account details.
  - registeredCard ([RegisteredCardModel](../../schemas/booking/RegisteredCardModel.md))
  - comment (string, null) - Additional information and comments
  - bookerComment (string, null) - Additional information and comment by the booker
  - created (string(date-time), req) - Date of creation
  - modified (string(date-time), req) - Date of last modification
  - reservations (array<[BookingReservationModel](../../schemas/booking/BookingReservationModel.md)>, null) - Reservations within this booking
- count (integer(int64), req) - Total count of items
204 No bookings found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [BookingListModel](../../schemas/booking/BookingListModel.md) ; feeds: [BookingBookingsByIdGet](BookingBookingsByIdGet.md), [BookingBookingsByIdPatch](BookingBookingsByIdPatch.md), [BookingBookingsByIdReservations$forcePost](BookingBookingsByIdReservations_forcePost.md), [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [FinanceRoutingsPost](../finance/FinanceRoutingsPost.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md), +1 more
