# booking/CreateReservationModel
type: object | 4 ops
With this request you can create a reservation

## Fields
- arrival (string, req) - Date and optional time of arrival
- departure (string, req) - Date and optional time of departure. Cannot be more than 5 years after arrival.
- adults (integer(int32), req) - Number of adults
- childrenAges (array<integer(int32)>, null) - Ages of the children
- comment (string, null) - Additional information and comments
- guestComment (string, null) - Additional information and comments by the guest
- externalCode (string, null) - Code in some system
- channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Distribution channel of the reservation. When set to ChannelManager, source is required. For all other channel codes, source must be omitted.
- source (string, null) - Required when channelCode is ChannelManager and must exactly match one of the supported sources.
- primaryGuest ([GuestModel](GuestModel.md))
- additionalGuests (array<[GuestModel](GuestModel.md)>, null) - Additional guests of the reservation.
- guaranteeType (string, null) enum: PM6Hold|CreditCard|Prepayment|Company - The guarantee that has to be applied for this reservation. It has to be the same or stronger than the minimum guarantee required by the selected rate plan
- travelPurpose (string, null) enum: Business|Leisure - Purpose of the trip, leisure or business
- timeSlices (array<[CreateReservationTimeSliceModel](CreateReservationTimeSliceModel.md)>, req) - Gross prices including services and taxes for each time slice. They will be applied to the reservation timeslices in the order specified from arrival to departure
- services (array<[BookReservationServiceModel](BookReservationServiceModel.md)>, null) - Additional services (extras, add-ons) that should be added to the reservation
- companyId (string, null) - Set this if this reservation belongs to a company
- corporateCode (string, null) - Corporate code provided during creation. Used to find offers during amend.
- prePaymentAmount ([MonetaryValueModel](MonetaryValueModel.md))
- commission ([CommissionModel](CommissionModel.md))
- promoCode (string, null) - The promo code associated with a certain special offer
- externalReferences ([CreateExternalReferencesModel](CreateExternalReferencesModel.md))
- registeredCard ([RegisteredCardModel](RegisteredCardModel.md))

Nested in: [AddReservationsModel](AddReservationsModel.md), [CreateBookingModel](CreateBookingModel.md)
Reaches 4 operation(s) through nesting; run `tools/spec uses booking/CreateReservationModel`
