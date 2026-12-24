# booking/BookingReservationModel
type: object | 2 ops

## Fields
- id (string, req) - Reservation id
- status (string, req) enum: Confirmed|InHouse|CheckedOut|Canceled|NoShow - Status of the reservation
- externalCode (string, null) - Code in external system
- channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Channel code Deprecated values: Homelike: Homelike channel is deprecated and no longer accepts new bookings or rate plans.
- source (string, null) - Source of the reservation (e.g Hotels.com, Orbitz, etc.)
- paymentAccount ([PaymentAccountModel](PaymentAccountModel.md))
- hasActivePaymentAccount (boolean) - True if the reservation has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the reservation has an active payment account without having to retrieve the payment account details.
- registeredCard ([RegisteredCardModel](RegisteredCardModel.md))
- arrival (string(date-time), req) - Date of arrival
- departure (string(date-time), req) - Date of departure
- adults (integer(int32), req) - Number of adults
- childrenAges (array<integer(int32)>, null) - The ages of the children
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- ratePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- services (array<[ReservationServiceItemModel](ReservationServiceItemModel.md)>, null) - The list of additional services (extras, add-ons) reserved for the stay
- guestComment (string, null) - Additional information and comment by the guest
- cancellationFee ([ReservationCancellationFeeModel](ReservationCancellationFeeModel.md), req)
- noShowFee ([ReservationNoShowFeeModel](ReservationNoShowFeeModel.md), req)
- company ([EmbeddedCompanyModel](EmbeddedCompanyModel.md))
- isPreCheckedIn (boolean) - Indicates whether the reservation is marked as pre-checked-in or not.
- isOpenForCharges (boolean, req) - Whether the reservation can accept charges on its folios. This is purely informational and no validation is performed on this field. Defaults to true.
- externalReferences ([ExternalReferencesModel](ExternalReferencesModel.md))

Nested in: [BookingItemModel](BookingItemModel.md), [BookingModel](BookingModel.md)
Reaches 2 operation(s) through nesting; run `tools/spec uses booking/BookingReservationModel`
