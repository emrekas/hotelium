# POST /booking/v1/groups
BookingGroupsPost | service: booking | tag: Group | kind: write
Summary: Creates a group booking.
Auth: oauth2, any of scopes: groups.create, reservations.manage, admin | fine-grained permission: core.groups.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreateGroupModel](../../schemas/booking/CreateGroupModel.md)
- name (string, req) [len 1..] - Name of the group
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
- bookerComment (string, null) - Additional information and comment by the booker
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
- propertyIds (array<string>, req) - List of property ids the group booking belongs to

## Responses
201 A new group booking was created. -> [GroupCreatedModel](../../schemas/booking/GroupCreatedModel.md) [headers: Location]
- id (string, req) - Id of newly created group booking

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreateGroupModel](../../schemas/booking/CreateGroupModel.md), [GroupCreatedModel](../../schemas/booking/GroupCreatedModel.md) ; needs: body.propertyIds <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md) ; feeds: [BookingBlocksPost](BookingBlocksPost.md), [BookingGroupsByIdDelete](BookingGroupsByIdDelete.md), [BookingGroupsByIdGet](BookingGroupsByIdGet.md), [BookingGroupsByIdHead](BookingGroupsByIdHead.md), [BookingGroupsByIdPatch](BookingGroupsByIdPatch.md), [BookingGroupsByIdReservationsPost](BookingGroupsByIdReservationsPost.md)
