# booking/BookerModel
type: object | 9 ops

## Fields
- title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title of the booker
- gender (string, null) enum: Female|Male|Other|Unknown - Gender of the booker
- firstName (string, null) - First name of the booker
- middleInitial (string, null) - Middle initial of the booker
- lastName (string, req) [len 1..] - Last name of the booker
- email (string, null) - Email address of the booker
- phone (string, null) - Phone number of the booker
- address ([PersonAddressModel](PersonAddressModel.md))
- nationalityCountryCode (string, null) - The booker's nationality, in ISO 3166-1 alpha-2 code
- identificationNumber (string, null) - The booker's identification number for the given identificationType.
- identificationIssueDate (string(date), null) - The issue date of the booker's identification document.
- identificationExpiryDate (string(date), null) - The expiry date of the booker's identification document.
- identificationType (string, null) enum: SocialInsuranceNumber|PassportNumber|IdNumber|DriverLicenseNumber|VisaNumber|ForeignerIdentityNumber|TaxIdentificationNumber|Other - The type of the identificationNumber
- company ([PersonCompanyModel](PersonCompanyModel.md))
- preferredLanguage (string, null) - ISO 639-1 language code (the language, not the country code): e.g. vi not vn, ja not jp, cs not cz, zh not cn.
- birthDate (string(date), null) - Birth date
- birthPlace (string, null) - The place of birth

Nested in: [BookingItemModel](BookingItemModel.md), [BookingModel](BookingModel.md), [CreateBookingModel](CreateBookingModel.md), [CreateGroupModel](CreateGroupModel.md), [GroupItemModel](GroupItemModel.md), [GroupModel](GroupModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 9 operation(s) through nesting; run `tools/spec uses booking/BookerModel`
