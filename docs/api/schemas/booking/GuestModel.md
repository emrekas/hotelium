# booking/GuestModel
type: object | 7 ops

## Fields
- title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title of the guest
- gender (string, null) enum: Female|Male|Other|Unknown - Gender of the guest Allowed values for this field depend on the country in which the property is located. Use /booking/v1/types/Gender/allowed-values to check what values are allowed.
- firstName (string, null) - First name of the guest
- middleInitial (string, null) - Middle initial of the guest
- lastName (string, req) [len 1..] - Last name of the guest
- secondLastName (string, null) - Second last name of the guest
- email (string, null) - Email address of the guest
- phone (string, null) - Phone number of the guest
- address ([PersonAddressModel](PersonAddressModel.md))
- nationalityCountryCode (string, null) - The guest's nationality, in ISO 3166-1 alpha-2 code
- identificationNumber (string, null) - The guest's identification number for the given identificationType.
- identificationAdditionalNumber (string, null) - The guest's additional identification number for the given identificationType.
- identificationIssueDate (string(date), null) - The issue date of the guest's identification document.
- identificationExpiryDate (string(date), null) - The expiry date of the guest's identification document.
- identificationIssuePlace (string, null) - The issue place of the guest's identification document.
- identificationType (string, null) enum: SocialInsuranceNumber|PassportNumber|IdNumber|DriverLicenseNumber|VisaNumber|ForeignerIdentityNumber|TaxIdentificationNumber|Other - The type of the identificationNumber Allowed values for this field depend on the country in which the property is located. Use /booking/v1/types/IdentificationType/allowed-values to check what values are allowed.
- personalTaxId (string, null) - The personal tax id of the guest
- company ([PersonCompanyModel](PersonCompanyModel.md))
- preferredLanguage (string, null) - ISO 639-1 language code (the language, not the country code): e.g. vi not vn, ja not jp, cs not cz, zh not cn.
- birthDate (string(date), null) - Guest's birthdate
- birthPlace (string, null) - Guest's place of birth
- birthFirstName (string, null) - Guest's first name right after birth
- birthLastName (string, null) - Guest's last name right after birth
- motherFirstName (string, null) - Guest's mother's first name
- motherLastName (string, null) - Guest's mother's last name
- borderCrossingPlace (string, null) - The place through which the guest crossed the border
- borderCrossingDate (string(date), null) - Date on which the guest crossed the border
- nextDestination (string, null) - The guest's next destination address
- relationshipToPrimaryGuest (string, null) enum: Grandparent|Grandchild|GreatGrandparent|GreatGrandchild|Parent|Child|Sibling|ParentInLaw|ChildInLaw|SiblingInLaw|Spouse|UncleOrAunt|NephewOrNiece|Guardian|Other - The relationship of the guest to the primary guest.
- vehicleRegistration ([VehicleRegistrationModel](VehicleRegistrationModel.md))

Nested in: [CreateReservationModel](CreateReservationModel.md), [PickUpReservationModel](PickUpReservationModel.md), [ReservationItemModel](ReservationItemModel.md), [ReservationModel](ReservationModel.md)
Reaches 7 operation(s) through nesting; run `tools/spec uses booking/GuestModel`
