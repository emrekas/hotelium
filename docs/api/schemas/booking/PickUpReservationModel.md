# booking/PickUpReservationModel
type: object | 1 op
With this request you can pick up a reservation

## Fields
- blockId (string, req) - ID of the block
- services (array<[BookReservationServiceModel](BookReservationServiceModel.md)>, null) - Additional services (extras, add-ons) that should be added to the reservation
- arrival (string, req) - Date of arrival and the optional time with UTC offset
- departure (string, req) - Date of departure and the optional time with UTC offset
- adults (integer(int32), req) - Number of adults
- childrenAges (array<integer(int32)>, null) - The ages of the children
- comment (string, null) - Additional information and comments
- guestComment (string, null) - Additional information and comment by the guest
- primaryGuest ([GuestModel](GuestModel.md))
- additionalGuests (array<[GuestModel](GuestModel.md)>, null) - Additional guests of the reservation.
- travelPurpose (string, null) enum: Business|Leisure - The purpose of the trip, leisure or business

Nested in: [PickUpReservationsModel](PickUpReservationsModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses booking/PickUpReservationModel`
