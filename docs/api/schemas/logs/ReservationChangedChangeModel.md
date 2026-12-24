# logs/ReservationChangedChangeModel
type: object | 1 op

## Fields
- isPreCheckedIn (boolean, null) - Indicates whether the reservation is marked as pre-checked-in or not.
- arrival (string(date-time), null) - Date of arrival
- departure (string(date-time), null) - Date of departure
- adults (integer(int32), null) - Number of adults
- childrenAges (array<integer(int32)>, null) - Value of ages of the children
- comment (string, null) - Comment
- guestComment (string, null) - Guest comment
- totalGrossAmount ([MonetaryValueModel](MonetaryValueModel.md))
- primaryGuest ([ReservationPersonChangeModel](ReservationPersonChangeModel.md))
- paymentAccount ([ReservationPaymentAccountChangeModel](ReservationPaymentAccountChangeModel.md))
- guaranteeType (string, null) enum: PM6Hold|CreditCard|Prepayment|Company|Ota - Guarantee type
- travelPurpose (string, null) enum: Business|Leisure - Travel purpose
- companyId (string, null) - Company id for this reservation
- noShowFee ([MonetaryValueModel](MonetaryValueModel.md))
- cancellationFee ([ReservationCancellationFeeChangeModel](ReservationCancellationFeeChangeModel.md))
- commissionAmount ([MonetaryValueModel](MonetaryValueModel.md))
- hasCityTax (boolean, null) - Whether the city tax has already been added to the reservation
- marketSegmentId (string, null) - Market segment id for this reservation

Nested in: [ReservationChangeModel](ReservationChangeModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationChangedChangeModel`
