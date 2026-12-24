# logs/ReservationPersonChangeModel
type: object | 1 op

## Fields
- title (string, null) enum: Mr|Ms|Dr|Prof|Mrs|Other - Title of the guest
- gender (string, null) enum: Female|Male|Other|Unknown - Gender of the booker
- firstName (string, null) - First name of the guest
- middleInitial (string, null) - Middle initial of the guest
- lastName (string, null) - Last name of the guest
- secondLastName (string, null) - Second last name of the guest
- email (string, null) - Email address of the guest
- phone (string, null) - Phone number of the guest
- address ([ReservationAddressChangeModel](ReservationAddressChangeModel.md))
- nationalityCountryCode (string, null) - The guest's nationality, in ISO 3166-1 alpha-2 code
- identificationNumber (string, null) - The guest's identification number for the given identificationType.
- identificationAdditionalNumber (string, null) - The guest's additional identification number for the given identificationType.
- identificationIssueDate (string(date), null) - The issue date of the guest's identification document.
- identificationExpiryDate (string(date), null) - The expiry date of the guest's identification document.
- identificationIssuePlace (string, null) - The issue place of the guest's identification document.
- identificationType (string, null) enum: SocialInsuranceNumber|PassportNumber|IdNumber|DriverLicenseNumber|VisaNumber|ForeignerIdentityNumber|TaxIdentificationNumber|Other - The type of the identificationNumber
- personalTaxId (string, null) - The personal tax id of the guest
- preferredLanguage (string, null) - Two-letter code (ISO Alpha-2) of a language preferred for contact
- birthDate (string(date), null) - Guest's birthdate
- birthPlace (string, null) - Guest's place of birth
- birthFirstName (string, null) - Guest's first name right after birth
- birthLastName (string, null) - Guest's last name right after birth
- motherFirstName (string, null) - Guest's mother's first name
- motherLastName (string, null) - Guest's mother's last name
- borderCrossingPlace (string, null) - The place through which the guest crossed the border
- borderCrossingDate (string(date), null) - Date on which the guest crossed the border
- nextDestination (string, null) - The guest's next destination address
- company ([ReservationCompanyChangeModel](ReservationCompanyChangeModel.md))
- relationshipToPrimaryGuest (string, null) enum: Grandparent|Grandchild|GreatGrandparent|GreatGrandchild|Parent|Child|Sibling|ParentInLaw|ChildInLaw|SiblingInLaw|Spouse|UncleOrAunt|NephewOrNiece|Guardian|Other - The relationship of the guest to the primary guest
- vehicleRegistration ([ReservationVehicleRegistrationChangeModel](ReservationVehicleRegistrationChangeModel.md))

Nested in: [ReservationAddedChangeModel](ReservationAddedChangeModel.md), [ReservationChangeModel](ReservationChangeModel.md), [ReservationChangedChangeModel](ReservationChangedChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationPersonChangeModel`
