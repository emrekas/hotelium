# logs/ReservationChangeModel
type: object | 1 op

## Fields
- changeType (string, req) enum: ReservationAdded|ReservationChanged|AdditionalGuestAdded|AdditionalGuestRemoved|AdditionalGuestChanged|TimeSliceAdded|TimeSliceRemoved|TimeSliceChanged|ExtraServiceAdded|ExtraServiceRemoved|ExtraServiceChanged|ValidationMessageAdded|ValidationMessageRemoved|UnitAssignmentLockChanged - The type of the change
- reservationAddedValue ([ReservationAddedChangeModel](ReservationAddedChangeModel.md))
- newReservationChangedValue ([ReservationChangedChangeModel](ReservationChangedChangeModel.md))
- oldReservationChangedValue ([ReservationChangedChangeModel](ReservationChangedChangeModel.md))
- newAdditionalGuestValue ([ReservationPersonChangeModel](ReservationPersonChangeModel.md))
- oldAdditionalGuestValue ([ReservationPersonChangeModel](ReservationPersonChangeModel.md))
- newTimeSliceValue ([ReservationTimeSliceChangeModel](ReservationTimeSliceChangeModel.md))
- oldTimeSliceValue ([ReservationTimeSliceChangeModel](ReservationTimeSliceChangeModel.md))
- newExtraServiceValue ([ReservationServiceChangeModel](ReservationServiceChangeModel.md))
- oldExtraServiceValue ([ReservationServiceChangeModel](ReservationServiceChangeModel.md))
- newValidationMessageValue ([ReservationValidationMessageChangeModel](ReservationValidationMessageChangeModel.md))
- oldValidationMessageValue ([ReservationValidationMessageChangeModel](ReservationValidationMessageChangeModel.md))

Nested in: [ReservationChangeLogItemModel](ReservationChangeLogItemModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses logs/ReservationChangeModel`
