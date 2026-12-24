# GET /booking/v1/reservations
BookingReservationsGet | service: booking | tag: Reservation | kind: read
Summary: Returns a list of all reservations, filtered by the specified parameters.
Returns a list of all reservations, filtered by the specified parameters. If no parameters are set, returns the entire list.
Auth: oauth2, any of scopes: reservations.read, reservations.manage, admin | fine-grained permission: core.reservations.read

## Parameters
- bookingId (query, string, opt) - Filter result by booking id
- propertyIds (query, array<string>, opt) - Filter result by requested properties
- ratePlanIds (query, array<string>, opt) - Filter result by requested rate plans
- companyIds (query, array<string>, opt) - Filter result by requested companies
- unitIds (query, array<string>, opt) - Filter result by assigned units
- unitGroupIds (query, array<string>, opt) - Filter result by requested unit groups
- unitGroupTypes (query, array<string>, opt) enum: BedRoom|MeetingRoom|EventSpace|ParkingLot|Other - Filter result by requested unit group types
- blockIds (query, array<string>, opt) - Filter result by requested blocks
- marketSegmentIds (query, array<string>, opt) - Filter result by requested market segments
- status (query, array<string>, opt) enum: Confirmed|InHouse|CheckedOut|Canceled|NoShow - Filter result by reservation status
- dateFilter (query, string, opt) enum: Arrival|Departure|Stay|Creation|Modification|Cancellation|ArrivalAndCheckIn|DepartureAndCheckOut - Filter by date and time attributes of reservation. Use in combination with the 'To' and 'From' attributes. All filters will check if the date specified by the filter type is between from (included) and to (excluded). The exception being filtering for 'stay', which will return all reservations that are overlapping with the interval specified by from and to.
- from (query, string(date-time), opt) - The start of the time interval. When filtering by date, at least one of 'from' and 'to' has to be specified
- to (query, string(date-time), opt) - The end of the time interval, must be larger than 'from'. When filtering by date, at least one of 'from' and 'to' has to be specified
- channelCode (query, array<string>, opt) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Filter result by the channel code
- sources (query, array<string>, opt) - Filter result by source
- validationMessageCategory (query, array<string>, opt) enum: OfferNotAvailable|AutoUnitAssignment|GuestLoyalty - Filter result by validation message category
- externalCode (query, string, opt) - Filter result by the external code. The result set will contain all reservations that have an external code starting with the provided value
- textSearch (query, string, opt) - Filters reservations by searching for the provided text across multiple fields. The search is case-insensitive and includes: - Booker information (first name, last name, email, company name) - Primary guest information (first name, last name, email, company name) - Additional guest information (first name, last name, email, company name) - Reservation details (external code, external references, reservation ID) - Unit name - Group name
- balanceFilter (query, array<string>, opt) - This will filter reservations based on their balance. You can provide an array of string expressions which all need to apply. Each expression has the form of 'OPERATION_VALUE' where VALUE needs to be of the valid format of the property type and OPERATION can be: 'eq' for equals 'neq' for not equals 'lt' for less than 'gt' for greater than 'lte' for less than or equals 'gte' for greater than or equals For instance 'eq_5' would mean the value should equal 5 'lte_7' would mean the value should be less than or equal to 7
- allFoliosHaveInvoice (query, boolean, opt) - If set to `true`, returns only reservations, in which all folios are closed and have an invoice. If set to `false`, returns only reservations, in which some of the folios are open or don't have an invoice
- isPreCheckedIn (query, boolean, opt) - If set to `true`, returns only the reservations marked as pre-checked-in. If set to `false`, returns only the reservations not marked as pre-checked-in.
- hasActivePaymentAccount (query, boolean, opt) - If set to `true`, returns only the reservations with an active payment account. If set to `false`, returns only the reservations without an active payment account.
- externalReferences (query, array<string>, opt) - This will filter all reservation where the provided external references have an exact match on at least one of the properties in Apaleo.Api.Modules.Booking.Models.Reservation.ExternalReferencesModel
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- sort (query, array<string>, opt) enum: arrival:asc|arrival:desc|departure:asc|departure:desc|created:asc|created:desc|updated:asc|updated:desc|balance:asc|balance:desc|id:asc|id:desc|firstname:asc|firstname:desc|lastname:asc|lastname:desc|unitname:asc|unitname:desc - List of all fields that can be used to sort the results. Possible values are: arrival:asc, arrival:desc, departure:asc, departure:desc, created:asc, created:desc, updated:asc, updated:desc, balance:asc, balance:desc, id:asc, id:desc, firstname:asc, firstname:desc, lastname:asc, lastname:desc, unitname:asc, unitname:desc. All other values will be silently ignored.
- expand (query, array<string>, opt) enum: booker|actions|timeSlices|services|assignedUnits|company - List of all embedded resources that should be expanded in the response. Possible values are: booker, actions, timeSlices, services, assignedUnits, company. All other values will be silently ignored.

## Responses
200 -> [ReservationListModel](../../schemas/booking/ReservationListModel.md)
- reservations (array<[ReservationItemModel](../../schemas/booking/ReservationItemModel.md)>, req) - List of reservations
  - id (string, req) - Reservation id
  - bookingId (string, req) - Booking id
  - blockId (string, null) - Block id
  - groupName (string, null) - Name of the group
  - status (string, req) enum: Confirmed|InHouse|CheckedOut|Canceled|NoShow - Status of the reservation
  - checkInTime (string(date-time), null) - Time of check-in
  - checkOutTime (string(date-time), null) - Time of check-out
  - cancellationTime (string(date-time), null) - Time of cancellation, if the reservation was canceled
  - noShowTime (string(date-time), null) - Time of setting no-show reservation status
  - property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - ratePlan ([EmbeddedRatePlanModel](../../schemas/booking/EmbeddedRatePlanModel.md), req)
  - unitGroup ([EmbeddedUnitGroupModel](../../schemas/booking/EmbeddedUnitGroupModel.md), req)
  - unit ([EmbeddedUnitModel](../../schemas/booking/EmbeddedUnitModel.md))
  - marketSegment ([EmbeddedMarketSegmentModel](../../schemas/booking/EmbeddedMarketSegmentModel.md))
  - totalGrossAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - arrival (string(date-time), req) - Date of arrival
  - departure (string(date-time), req) - Date of departure
  - created (string(date-time), req) - Date of creation
  - modified (string(date-time), req) - Date of last modification
  - adults (integer(int32), req) - Number of adults
  - childrenAges (array<integer(int32)>, null) - The ages of the children
  - comment (string, null) - Additional information and comments
  - guestComment (string, null) - Additional information and comment by the guest
  - externalCode (string, null) - Code in external system
  - channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Channel code Deprecated values: Homelike: Homelike channel is deprecated and no longer accepts new bookings or rate plans.
  - source (string, null) - Source of the reservation (e.g Hotels.com, Orbitz, etc.)
  - primaryGuest ([GuestModel](../../schemas/booking/GuestModel.md))
  - additionalGuests (array<[GuestModel](../../schemas/booking/GuestModel.md)>, null) - Additional guests of the reservation.
  - booker ([BookerModel](../../schemas/booking/BookerModel.md))
  - paymentAccount ([PaymentAccountModel](../../schemas/booking/PaymentAccountModel.md))
  - hasActivePaymentAccount (boolean) - True if the reservation has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the reservation has an active payment account without having to retrieve the payment account details.
  - registeredCard ([RegisteredCardModel](../../schemas/booking/RegisteredCardModel.md))
  - guaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company|Ota - The strongest guarantee for the rate plans booked in this reservation
  - cancellationFee ([ReservationCancellationFeeModel](../../schemas/booking/ReservationCancellationFeeModel.md), req)
  - noShowFee ([ReservationNoShowFeeModel](../../schemas/booking/ReservationNoShowFeeModel.md), req)
  - travelPurpose (string, null) enum: Business|Leisure - The purpose of the trip, leisure or business
  - balance ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - assignedUnits (array<[ReservationAssignedUnitModel](../../schemas/booking/ReservationAssignedUnitModel.md)>, null) - The list of units assigned to this reservation
  - timeSlices (array<[TimeSliceModel](../../schemas/booking/TimeSliceModel.md)>, null) - The list of time slices with the reserved units / unit groups for the stay
  - services (array<[ReservationServiceItemModel](../../schemas/booking/ReservationServiceItemModel.md)>, null) - The list of additional services (extras, add-ons) reserved for the stay
  - validationMessages (array<[ReservationValidationMessageModel](../../schemas/booking/ReservationValidationMessageModel.md)>, null) - Validation rules are applied to reservations during their lifetime. For example a reservation that was created while the house or unit group is already fully booked. Whenever a rule was or is currently violated, a validation message will be added to this list. They can be deleted whenever the hotel staff worked them off.
  - actions (array<[ActionModel[ReservationAction,NotAllowedReservationActionReason]](../../schemas/booking/ActionModel_ReservationAction_NotAllowedReservationActionReason.md)>, null) - The list of actions for this reservation
  - company ([EmbeddedCompanyModel](../../schemas/booking/EmbeddedCompanyModel.md))
  - corporateCode (string, null) - Corporate code provided during creation. Used to find offers during amend.
  - allFoliosHaveInvoice (boolean) - Whether all folios of a reservation have an invoice
  - hasCityTax (boolean, req) - Whether the city tax has already been added to the reservation. Set to false, if the property does not have city tax configured
  - commission ([CommissionModel](../../schemas/booking/CommissionModel.md))
  - promoCode (string, null) - The promo code associated with a certain special offer used to create the reservation
  - isPreCheckedIn (boolean) - Indicates whether the reservation is marked as pre-checked-in or not.
  - isOpenForCharges (boolean, req) - Whether the reservation can accept charges on its folios. This is purely informational and no validation is performed on this field. Defaults to true.
  - externalReferences ([ExternalReferencesModel](../../schemas/booking/ExternalReferencesModel.md))
  - isUnitAssignmentLocked (boolean) - Indicates whether the unit assignments for this reservation are locked
- count (integer(int64), req) - Total count of items
204 No reservations found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReservationListModel](../../schemas/booking/ReservationListModel.md) ; feeds: [AvailabilityReservationsByIdUnitsGet](../availability/AvailabilityReservationsByIdUnitsGet.md), [BookingReservation-actionsByIdAdd-city-taxPut](BookingReservation-actionsByIdAdd-city-taxPut.md), [BookingReservation-actionsByIdAmend$forcePut](BookingReservation-actionsByIdAmend_forcePut.md), [BookingReservation-actionsByIdAmendPut](BookingReservation-actionsByIdAmendPut.md), [BookingReservation-actionsByIdAssign-unitByUnitIdPut](BookingReservation-actionsByIdAssign-unitByUnitIdPut.md), [BookingReservation-actionsByIdAssign-unitPut](BookingReservation-actionsByIdAssign-unitPut.md), +18 more
