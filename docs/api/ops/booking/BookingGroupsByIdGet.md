# GET /booking/v1/groups/{id}
BookingGroupsByIdGet | service: booking | tag: Group | kind: read
Summary: Returns a specific group booking.
Retrieves a specific group booking with all its related blocks
Auth: oauth2, any of scopes: groups.read, reservations.read, reservations.manage, admin | fine-grained permission: core.groups.read

## Parameters
- id (path, string, req) - Id of the group booking to be retrieved.
- expand (query, array<string>, opt) enum: blocks|actions - List of all embedded resources that should be expanded in the response. Possible values are: blocks, actions. All other values will be silently ignored.

## Responses
200 Success -> [GroupModel](../../schemas/booking/GroupModel.md)
- id (string, req) - Group id
- name (string, req) [len 1..] - Name of the group
- from (string(date-time), null) - Start date and time of the earliest block for this group
- to (string(date-time), null) - End date and time of the latest block for this group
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
- comment (string, null) - Additional information and comments
- bookerComment (string, null) - Additional information and comment by the booker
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
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification
- blocks (array<[GroupBlockModel](../../schemas/booking/GroupBlockModel.md)>, null) - Blocks within this group
  - id (string, req) - Block id
  - status (string, req) enum: Tentative|Definite|Canceled|Optional - Status of the block
  - property ([EmbeddedPropertyModel](../../schemas/booking/EmbeddedPropertyModel.md), req)
  - ratePlan ([EmbeddedRatePlanModel](../../schemas/booking/EmbeddedRatePlanModel.md), req)
  - unitGroup ([EmbeddedUnitGroupModel](../../schemas/booking/EmbeddedUnitGroupModel.md), req)
  - marketSegment ([EmbeddedMarketSegmentModel](../../schemas/booking/EmbeddedMarketSegmentModel.md))
  - grossDailyRate ([MonetaryValueModel](../../schemas/booking/MonetaryValueModel.md), req)
  - rateIncludesCityTax (boolean) - Whether the gross daily rate includes the city taxes that are configured as included in the rate. They're deducted from it for the guests of a picked up reservation. Blocks created before this was introduced don't include them, until their gross daily rate is changed
  - from (string(date-time), req) - Start date and time from which the inventory will be blocked
  - to (string(date-time), req) - End date and time until which the inventory will be blocked
  - blockedUnits (integer(int32), req) - Number of units blocked
  - pickedReservations (integer(int32), req) - Number of reservations already picked from this block
  - created (string(date-time), req) - Date of creation
  - modified (string(date-time), req) - Date of last modification
- actions (array<[ActionModel[GroupAction,NotAllowedGroupActionReason]](../../schemas/booking/ActionModel_GroupAction_NotAllowedGroupActionReason.md)>, null) - The list of actions for this group
  - action (string, req) enum: Delete
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedGroupActionReason]](../../schemas/booking/ActionReasonModel_NotAllowedGroupActionReason.md)>, null)
- propertyIds (array<string>, req) - The list of property ids this group belongs to

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [GroupModel](../../schemas/booking/GroupModel.md) ; needs: id <- [BookingGroupsGet](BookingGroupsGet.md), [BookingGroupsPost](BookingGroupsPost.md)
