# logs/ReservationAddedChangeModel
type: object | 1 op

## Fields
- arrival (string(date-time), req) - Date of arrival
- departure (string(date-time), req) - Date of departure
- status (string, req) enum: Confirmed|InHouse|CheckedOut|Canceled|NoShow - Status of the reservation
- blockId (string, null) - Block id
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- adults (integer(int32), req) - Number of adults
- comment (string, null) - Additional information and comments
- guestComment (string, null) - Additional information and comment by the guest
- externalCode (string, null) - Code in external system
- channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Channel code Deprecated values: Homelike: Homelike channel is deprecated and no longer accepts new bookings or rate plans.
- source (string, null) - Source of the reservation (e.g Hotels.com, Orbitz, etc.)
- primaryGuest ([ReservationPersonChangeModel](ReservationPersonChangeModel.md))
- childrenAges (array<integer(int32)>, null) - The ages of the children
- additionalGuests (array<[ReservationPersonChangeModel](ReservationPersonChangeModel.md)>, null) - Additional guests of the reservation.
- paymentAccount ([ReservationPaymentAccountChangeModel](ReservationPaymentAccountChangeModel.md))
- timeSlices (array<[ReservationTimeSliceChangeModel](ReservationTimeSliceChangeModel.md)>, req) - The list of time slices
- extraServices (array<[ReservationServiceChangeModel](ReservationServiceChangeModel.md)>, null) - The list of additional services (extras, add-ons) reserved for the stay
- guaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company|Ota - The strongest guarantee for the rate plans booked in this reservation
- cancellationFee ([ReservationCancellationFeeChangeModel](ReservationCancellationFeeChangeModel.md), req)
- noShowFee ([MonetaryValueModel](MonetaryValueModel.md), req)
- travelPurpose (string, null) enum: Business|Leisure - The purpose of the trip, leisure or business
- prePaymentAmount ([MonetaryValueModel](MonetaryValueModel.md))
- validationMessages (array<[ReservationValidationMessageChangeModel](ReservationValidationMessageChangeModel.md)>, null) - The list of validation messages
- companyId (string, null) - Company id for this reservation
- hasCityTax (boolean, req) - Whether the city tax has already been added to the reservation. Set to false, if the property does not have city tax configured
- marketSegmentId (string, null) - Market segment id for this reservation

Nested in: [ReservationChangeModel](ReservationChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationAddedChangeModel`
