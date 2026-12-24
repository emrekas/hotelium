# GET /booking/v1/reservations/$count
BookingReservations$countGet | service: booking | tag: Reservation | kind: read
Summary: Returns the number of reservations fulfilling the criteria specified in the parameters.
If no parameters are set, returns the total count of reservations.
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

## Responses
200 Success -> [CountModel](../../schemas/booking/CountModel.md)
- count (integer(int64), req)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [CountModel](../../schemas/booking/CountModel.md) ; also used by: CountModel: [BookingBlocks$countGet](BookingBlocks_countGet.md), [BookingGroups$countGet](BookingGroups_countGet.md)
