# GET /booking/v1/bookings/{id}
BookingBookingsByIdGet | service: booking | tag: Booking | kind: read
Summary: Returns a specific booking.
Retrieves a booking with all its reservations.
Auth: oauth2, any of scopes: reservations.read, reservations.manage, admin | fine-grained permission: core.bookings.read

## Parameters
- id (path, string, req) - Id of the booking to be retrieved.
- expand (query, array<string>, opt) enum: property|unitGroup|ratePlan|services|reservations|propertyValues - List of all embedded resources that should be expanded in the response. Possible values are: property, unitGroup, ratePlan, services, reservations, propertyValues. All other values will be silently ignored.

## Responses
200 Success -> [BookingModel](../../schemas/booking/BookingModel.md)
- id (string, req) - Booking id
- groupId (string, null) - Group id
- booker ([BookerModel](../../schemas/booking/BookerModel.md))
  - title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title of the booker
  - gender (string, null) enum: Female|Male|Other|Unknown - Gender of the booker
  - firstName (string, null) - First name of the booker
  - middleInitial (string, null) - Middle initial of the booker
  - lastName (string, req) [len 1..] - Last name of the booker
  - email (string, null) - Email address of the booker
  - phone (string, null) - Phone number of the booker
  - address ([PersonAddressModel](../../schemas/booking/PersonAddressModel.md))
  - nationalityCountryCode (string, null) - The booker's nationality, in ISO 3166-1 alpha-2 code
  - identificationNumber (string, null) - The booker's identification number for the given identificationType.
  - identificationIssueDate (string(date), null) - The issue date of the booker's identification document.
  - identificationExpiryDate (string(date), null) - The expiry date of the booker's identification document.
  - identificationType (string, null) enum: SocialInsuranceNumber|PassportNumber|IdNumber|DriverLicenseNumber|VisaNumber|ForeignerIdentityNumber|TaxIdentificationNumber|Other - The type of the identificationNumber
  - company ([PersonCompanyModel](../../schemas/booking/PersonCompanyModel.md))
  - preferredLanguage (string, null) - ISO 639-1 language code (the language, not the country code): e.g. vi not vn, ja not jp, cs not cz, zh not cn.
  - birthDate (string(date), null) - Birth date
  - birthPlace (string, null) - The place of birth
- paymentAccount ([PaymentAccountModel](../../schemas/booking/PaymentAccountModel.md))
  - accountNumber (string, null) - The account number (e.g. masked credit card number or last 4 digits)
  - accountHolder (string, null) - The account holder (e.g. card holder)
  - expiryMonth (string, null) - The credit card's expiration month
  - expiryYear (string, null) - The credit card's expiration year
  - paymentMethod (string, null) - The payment method (e.g. Visa)
  - payerEmail (string, null) - The email address of the shopper / customer
  - payerReference (string, null) - The payer reference. It is used to make recurring captures and its usage is allowed only in the scope of the booking. For the reason above this is a write-only field.
  - isVirtual (boolean) - Indicates if the payment account is a virtual credit card. If not specified it defaults to 'false'
  - isActive (boolean, req) - Indicates if the payment account can be used for capturing payments. A payment account is active, when it has a valid payer reference set
  - inactiveReason (string, null) - A reason why account is inactive
- hasActivePaymentAccount (boolean) - True if the booking has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the booking has an active payment account without having to retrieve the payment account details.
- registeredCard ([RegisteredCardModel](../../schemas/booking/RegisteredCardModel.md))
  - cardNumber (string, null) [len ..4] - The last 4 characters of the card number
  - cardHolder (string, null) - The account holder (e.g. cardholder)
  - expiryMonth (string, null) - The credit card's expiration month
  - expiryYear (string, null) - The credit card's expiration year
  - paymentMethod (string, null) - The payment method (e.g. Visa)
  - payerEmail (string, null) - The email address of the shopper / customer
  - note (string, null) - Optional information, e.g. about card activation or failure to do so
  - isVirtual (boolean) - Indicates if the payment account is a virtual credit card.
- comment (string, null) - Additional information and comments
- bookerComment (string, null) - Additional information and comment by the booker
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification
- propertyValues (array<[PropertyValueModel](../../schemas/booking/PropertyValueModel.md)>, null) - Property specific values like total amount and balance
  - property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - totalGrossAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - balance ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
- reservations (array<[BookingReservationModel](../../schemas/booking/BookingReservationModel.md)>, null) - Reservations within this booking
  - id (string, req) - Reservation id
  - status (string, req) enum: Confirmed|InHouse|CheckedOut|Canceled|NoShow - Status of the reservation
  - externalCode (string, null) - Code in external system
  - channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Channel code Deprecated values: Homelike: Homelike channel is deprecated and no longer accepts new bookings or rate plans.
  - source (string, null) - Source of the reservation (e.g Hotels.com, Orbitz, etc.)
  - paymentAccount ([PaymentAccountModel](../../schemas/booking/PaymentAccountModel.md))
  - hasActivePaymentAccount (boolean) - True if the reservation has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the reservation has an active payment account without having to retrieve the payment account details.
  - registeredCard ([RegisteredCardModel](../../schemas/booking/RegisteredCardModel.md))
  - arrival (string(date-time), req) - Date of arrival
  - departure (string(date-time), req) - Date of departure
  - adults (integer(int32), req) - Number of adults
  - childrenAges (array<integer(int32)>, null) - The ages of the children
  - totalGrossAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - ratePlan ([EmbeddedRatePlanModel](../../schemas/booking/EmbeddedRatePlanModel.md), req)
  - unitGroup ([EmbeddedUnitGroupModel](../../schemas/booking/EmbeddedUnitGroupModel.md), req)
  - services (array<[ReservationServiceItemModel](../../schemas/booking/ReservationServiceItemModel.md)>, null) - The list of additional services (extras, add-ons) reserved for the stay
  - guestComment (string, null) - Additional information and comment by the guest
  - cancellationFee ([ReservationCancellationFeeModel](../../schemas/booking/ReservationCancellationFeeModel.md), req)
  - noShowFee ([ReservationNoShowFeeModel](../../schemas/booking/ReservationNoShowFeeModel.md), req)
  - company ([EmbeddedCompanyModel](../../schemas/booking/EmbeddedCompanyModel.md))
  - isPreCheckedIn (boolean) - Indicates whether the reservation is marked as pre-checked-in or not.
  - isOpenForCharges (boolean, req) - Whether the reservation can accept charges on its folios. This is purely informational and no validation is performed on this field. Defaults to true.
  - externalReferences ([ExternalReferencesModel](../../schemas/booking/ExternalReferencesModel.md))

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [BookingModel](../../schemas/booking/BookingModel.md) ; needs: id <- [BookingBookings$forcePost](BookingBookings_forcePost.md), [BookingBookingsGet](BookingBookingsGet.md), [BookingBookingsPost](BookingBookingsPost.md)
