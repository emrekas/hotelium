# booking/ReservationModel
type: object | 1 op

## Fields
- id (string, req) - Reservation id
- bookingId (string, req) - Booking id
- blockId (string, null) - Block id
- groupName (string, null) - Name of the group
- status (string, req) enum: Confirmed|InHouse|CheckedOut|Canceled|NoShow - Status of the reservation
- checkInTime (string(date-time), null) - Time of check-in
- checkOutTime (string(date-time), null) - Time of check-out
- cancellationTime (string(date-time), null) - Time of cancellation, if the reservation was canceled
- noShowTime (string(date-time), null) - Time of setting no-show reservation status
- unit ([EmbeddedUnitModel](EmbeddedUnitModel.md))
- property ([EmbeddedPropertyModel](EmbeddedPropertyModel.md), req)
- ratePlan ([EmbeddedRatePlanModel](EmbeddedRatePlanModel.md), req)
- unitGroup ([EmbeddedUnitGroupModel](EmbeddedUnitGroupModel.md), req)
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md), req)
- arrival (string(date-time), req) - Date of arrival
- departure (string(date-time), req) - Date of departure
- created (string(date-time), req) - Date of creation
- modified (string(date-time), req) - Date of last modification
- adults (integer(int32), req) - Number of adults
- childrenAges (array<integer(int32)>, null) - The ages of the children
- comment (string, null) - Additional information and comments
- guestComment (string, null) - Additional information and comment by the guest
- externalCode (string, null) - Code in external system
- channelCode (string, req) enum: Direct|BookingCom|Ibe|ChannelManager|Expedia|Homelike|Hrs|AltoVita|DesVu|Gimsi - Channel code Deprecated values: Homelike: Homelike channel is deprecated and no longer accepts new bookings or rate plans.
- source (string, null) - Source of the reservation (e.g Hotels.com, Orbitz, etc.)
- primaryGuest ([GuestModel](GuestModel.md))
- additionalGuests (array<[GuestModel](GuestModel.md)>, null) - Additional guests of the reservation.
- booker ([BookerModel](BookerModel.md))
- paymentAccount ([PaymentAccountModel](PaymentAccountModel.md))
- hasActivePaymentAccount (boolean) - True if the reservation has at least one active payment account, false otherwise. This is a read-only property and is not set by the client. It is used to determine if the reservation has an active payment account without having to retrieve the payment account details.
- registeredCard ([RegisteredCardModel](RegisteredCardModel.md))
- timeSlices (array<[TimeSliceModel](TimeSliceModel.md)>, null) - The list of time slices with the reserved units / unit groups for the stay
- services (array<[ReservationServiceItemModel](ReservationServiceItemModel.md)>, null) - The list of additional services (extras, add-ons) reserved for the stay
- guaranteeType (string, req) enum: PM6Hold|CreditCard|Prepayment|Company|Ota - The strongest guarantee for the rate plans booked in this reservation
- cancellationFee ([ReservationCancellationFeeModel](ReservationCancellationFeeModel.md), req)
- noShowFee ([ReservationNoShowFeeModel](ReservationNoShowFeeModel.md), req)
- travelPurpose (string, null) enum: Business|Leisure - The purpose of the trip, leisure or business
- balance ([MonetaryValueModel](MonetaryValueModel.md), req)
- assignedUnits (array<[ReservationAssignedUnitModel](ReservationAssignedUnitModel.md)>, null) - The list of units assigned to this reservation
- validationMessages (array<[ReservationValidationMessageModel](ReservationValidationMessageModel.md)>, null) - Validation rules are applied to reservations during their lifetime. For example a reservation that was created while the house or unit group is already fully booked. Whenever a rule was or is currently violated, a validation message will be added to this list. They can be deleted whenever the hotel staff worked them off.
- actions (array<[ActionModel[ReservationAction,NotAllowedReservationActionReason]](ActionModel_ReservationAction_NotAllowedReservationActionReason.md)>, null) - The list of actions for this reservation
- company ([EmbeddedCompanyModel](EmbeddedCompanyModel.md))
- corporateCode (string, null) - Corporate code provided during creation. Used to find offers during amend.
- allFoliosHaveInvoice (boolean) - Whether all folios of a reservation have an invoice
- taxDetails (array<[TaxDetailModel](TaxDetailModel.md)>, req) - Tax breakdown, displaying net and tax amount for each VAT type
- hasCityTax (boolean, req) - Whether the city tax has already been added to the reservation. Set to false, if the property does not have city tax configured
- commission ([CommissionModel](CommissionModel.md))
- promoCode (string, null) - The promo code associated with a certain special offer used to create the reservation
- payableAmount ([PayableAmountModel](PayableAmountModel.md), req)
- isPreCheckedIn (boolean) - Indicates whether the reservation is marked as pre-checked-in or not.
- isOpenForCharges (boolean, req) - Whether the reservation can accept charges on its folios. This is purely informational and no validation is performed on this field. Defaults to true.
- marketSegment ([EmbeddedMarketSegmentModel](EmbeddedMarketSegmentModel.md))
- externalReferences ([ExternalReferencesModel](ExternalReferencesModel.md))
- isUnitAssignmentLocked (boolean) - Indicates whether the unit assignments for this reservation are locked

Used by (response): [BookingReservationsByIdGet](../../ops/booking/BookingReservationsByIdGet.md)
