# POST /booking/v1/bookings/$force
BookingBookings$forcePost | service: booking | tag: Booking | kind: write
Summary: Creates a booking for one or more reservations regardless of availability or restrictions.
Creates a booking taking a list of reservations as input.
Auth: oauth2, any of scopes: reservations.force-create, reservations.force-manage, admin | fine-grained permission: core.bookings.create.force

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateBookingModel](../../schemas/booking/CreateBookingModel.md)
- paymentAccount ([CreatePaymentAccountModel](../../schemas/booking/CreatePaymentAccountModel.md))
  - accountNumber (string, null) - The account number (e.g. masked credit card number or last 4 digits)
  - accountHolder (string, null) - The account holder (e.g. card holder)
  - expiryMonth (string, null) - The credit card's expiration month
  - expiryYear (string, null) - The credit card's expiration year
  - paymentMethod (string, null) - The payment method (e.g. visa)
  - payerEmail (string, null) - The email address of the shopper / customer
  - payerReference (string, null) - The reference used to uniquely identify the shopper (e.g. user ID or account ID). Used for recurring payments
  - isVirtual (boolean) - Indicates if the payment account is a virtual credit card. If not specified it defaults to 'false'
  - inactiveReason (string, null) - A reason why account is inactive when PayerReference was not provided - DEPRECATED: InactiveReason is deprecated. To add a payment account that is not yet active, use a RegisteredCard instead
- registeredCard ([RegisteredCardModel](../../schemas/booking/RegisteredCardModel.md))
  - cardNumber (string, null) [len ..4] - The last 4 characters of the card number
  - cardHolder (string, null) - The account holder (e.g. cardholder)
  - expiryMonth (string, null) - The credit card's expiration month
  - expiryYear (string, null) - The credit card's expiration year
  - paymentMethod (string, null) - The payment method (e.g. Visa)
  - payerEmail (string, null) - The email address of the shopper / customer
  - note (string, null) - Optional information, e.g. about card activation or failure to do so
  - isVirtual (boolean) - Indicates if the payment account is a virtual credit card.
- booker ([BookerModel](../../schemas/booking/BookerModel.md), req)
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
- comment (string, null) - Additional information and comments
- bookerComment (string, null) - Additional information and comments by the booker
- reservations (array<[CreateReservationModel](../../schemas/booking/CreateReservationModel.md)>, req) - List of reservations to create
  - arrival (string, req) - Date and optional time of arrival
  - departure (string, req) - Date and optional time of departure. Cannot be more than 5 years after arrival.
  - adults (integer(int32), req) - Number of adults
  - childrenAges (array<integer(int32)>, null) - Ages of the children
  - comment (string, null) - Additional information and comments
  - guestComment (string, null) - Additional information and comments by the guest
  - externalCode (string, null) - Code in some system
  - channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Distribution channel of the reservation. When set to ChannelManager, source is required. For all other channel codes, source must be omitted.
  - source (string, null) - Required when channelCode is ChannelManager and must exactly match one of the supported sources.
  - primaryGuest ([GuestModel](../../schemas/booking/GuestModel.md))
  - additionalGuests (array<[GuestModel](../../schemas/booking/GuestModel.md)>, null) - Additional guests of the reservation.
  - guaranteeType (string, null) enum: PM6Hold|CreditCard|Prepayment|Company - The guarantee that has to be applied for this reservation. It has to be the same or stronger than the minimum guarantee required by the selected rate plan
  - travelPurpose (string, null) enum: Business|Leisure - Purpose of the trip, leisure or business
  - timeSlices (array<[CreateReservationTimeSliceModel](../../schemas/booking/CreateReservationTimeSliceModel.md)>, req) - Gross prices including services and taxes for each time slice. They will be applied to the reservation timeslices in the order specified from arrival to departure
  - services (array<[BookReservationServiceModel](../../schemas/booking/BookReservationServiceModel.md)>, null) - Additional services (extras, add-ons) that should be added to the reservation
  - companyId (string, null) - Set this if this reservation belongs to a company
  - corporateCode (string, null) - Corporate code provided during creation. Used to find offers during amend.
  - prePaymentAmount ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md))
  - commission ([CommissionModel](../../schemas/booking/CommissionModel.md))
  - promoCode (string, null) - The promo code associated with a certain special offer
  - externalReferences ([CreateExternalReferencesModel](../../schemas/booking/CreateExternalReferencesModel.md))
  - registeredCard ([RegisteredCardModel](../../schemas/booking/RegisteredCardModel.md))
- transactionReference (string, null) - The reference of a payment transaction. This should be set when a payment transaction has been initiated and should be used to complete the transaction upon reservation creation. When set, the payment transaction completion is always triggered regardless of the reservation guarantee type and payment automation settings.

## Responses
201 All new reservations were created. -> [BookingCreatedModel](../../schemas/booking/BookingCreatedModel.md) [headers: Location]
- id (string, req) - Booking id
- reservationIds (array<[ReservationCreatedModel](../../schemas/booking/ReservationCreatedModel.md)>, req) - List of ids for newly created reservations
  - id (string, req) - Id of the reservation

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [BookingCreatedModel](../../schemas/booking/BookingCreatedModel.md), [CreateBookingModel](../../schemas/booking/CreateBookingModel.md) ; also used by: BookingCreatedModel: [BookingBookingsPost](BookingBookingsPost.md) | CreateBookingModel: [BookingBookingsPost](BookingBookingsPost.md) ; feeds: [BookingBookingsByIdGet](BookingBookingsByIdGet.md), [BookingBookingsByIdPatch](BookingBookingsByIdPatch.md), [BookingBookingsByIdReservations$forcePost](BookingBookingsByIdReservations_forcePost.md), [BookingBookingsByIdReservationsPost](BookingBookingsByIdReservationsPost.md), [FinanceRoutingsPost](../finance/FinanceRoutingsPost.md)
