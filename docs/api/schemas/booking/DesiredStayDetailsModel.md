# booking/DesiredStayDetailsModel
type: object | 2 ops

## Fields
- arrival (string, req) - Date and optional time of arrival
- departure (string, req) - Date and optional time of departure. Cannot be more than 5 years after arrival.
- adults (integer(int32), req) - Number of adults
- childrenAges (array<integer(int32)>, null) - Ages of the children
- requote (boolean, null) - Whether the prices for time slices with no change to the rate plan should be re-quoted based on current prices, or if only additions like change of number of adults should be calculated. If a reservation is part of a block, the time slices prices will always be re-quoted to the current price of the block. Defaults to 'false'.
- timeSlices (array<[DesiredTimeSliceModel](DesiredTimeSliceModel.md)>, req) - The list of time slices

Example: {"adults":1,"arrival":"2026-11-19T17:00:00+01:00","childrenAges":[6],"departure":"2026-11-21T11:00:00+01:00","requote":false,"timeSlices":[{"ratePlanId":"MUC-NONREF-DBL","totalGrossAmount":{"amount":86,"currency":"EUR"}},{"ratePlanId":"MUC-NONREF-DBL","totalGrossAmount":{"amount":101,"currency":"EUR"}}]}

Used by (request): [BookingReservation-actionsByIdAmend$forcePut](../../ops/booking/BookingReservation-actionsByIdAmend_forcePut.md), [BookingReservation-actionsByIdAmendPut](../../ops/booking/BookingReservation-actionsByIdAmendPut.md)
