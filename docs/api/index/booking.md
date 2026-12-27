# booking (77 ops)
Back: [index.md](../index.md) | Op files: `../ops/booking/<opId>.md` | Schemas: `../schemas/booking/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### Authorization
GET /booking/v1/authorizations - Returns a list of authorizations based on the query parameters [BookingAuthorizationsGet] -> AuthorizationListModel | R
POST /booking/v1/authorizations/by-authorization - Creates the authorization based on an existing pre-authorization created prior directly with the payment service provid… [BookingAuthorizationsBy-authorizationPost] -> AuthorizationCreatedModel | W | body: CreateAuthorizationRequest
POST /booking/v1/authorizations/by-link - Creates a link to a payment form that allows guests to complete the authorization [BookingAuthorizationsBy-linkPost] -> AuthorizationCreatedModel | W | body: CreatePaymentLinkAuthorizationRequest
POST /booking/v1/authorizations/by-payment-account - Creates authorization by using a previously created payment account [BookingAuthorizationsBy-payment-accountPost] -> AuthorizationCreatedModel | W | body: CreatePaymentAccountAuthorizationRequest
POST /booking/v1/authorizations/by-terminal - Creates the authorization by using the terminal [BookingAuthorizationsBy-terminalPost] -> AuthorizationCreatedModel | W | body: CreateTerminalAuthorizationRequest
GET /booking/v1/authorizations/{id} - Returns a single authorization by ID [BookingAuthorizationsByIdGet] -> AuthorizationModel | R | req: id
### AuthorizationActions
PUT /booking/v1/authorization-actions/{authorizationId}/cancel - Cancels the authorization [BookingAuthorization-actionsByAuthorizationIdCancelPut] -> 204 | D | req: authorizationId
PUT /booking/v1/authorization-actions/{authorizationId}/expire-payment-link - Expires the pending payment link with the payment provider and updates the status to Expired [BookingAuthorization-actionsByAuthorizationIdExpire-payment-linkPut] -> 204 | W | req: authorizationId
PUT /booking/v1/authorization-actions/{authorizationId}/refresh - Updates the requested amount and extends the expiry date of the authorization [BookingAuthorization-actionsByAuthorizationIdRefreshPut] -> 202 | W | req: authorizationId | body: AuthorizationRefreshRequest
### Block
GET /booking/v1/blocks - Returns a list of blocks [BookingBlocksGet] -> BlockListModel | R
POST /booking/v1/blocks - Creates a block [BookingBlocksPost] -> BlockCreatedModel | W | body: CreateBlockModel
GET /booking/v1/blocks/$count - Returns number of blocks [BookingBlocks$countGet] -> CountModel | R
GET /booking/v1/blocks/{id} - Returns a specific block. [BookingBlocksByIdGet] -> BlockModel | R | req: id
DELETE /booking/v1/blocks/{id} - Delete a specific block [BookingBlocksByIdDelete] -> 204 | D | req: id
PATCH /booking/v1/blocks/{id} - Allows to modify certain block properties [BookingBlocksByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /booking/v1/blocks/{id} - Check if a block exists [BookingBlocksByIdHead] -> 200 | R | req: id
### BlockActions
PUT /booking/v1/block-actions/{id}/amend - Allow to modify a block [BookingBlock-actionsByIdAmendPut] -> 204 | W | req: id | body: ReplaceBlockModel
PUT /booking/v1/block-actions/{id}/cancel - Cancel a block. [BookingBlock-actionsByIdCancelPut] -> 204 | D | req: id
PUT /booking/v1/block-actions/{id}/confirm - Confirm a block. [BookingBlock-actionsByIdConfirmPut] -> 204 | W | req: id
PUT /booking/v1/block-actions/{id}/cutoff-optional - Apply the optional cutoff behavior for a block whose cutoff has been reached. [BookingBlock-actionsByIdCutoff-optionalPut] -> 204 | W | req: id | body: CutoffOptionalBlockModel
PUT /booking/v1/block-actions/{id}/release - Release a block. [BookingBlock-actionsByIdReleasePut] -> 204 | W | req: id
PUT /booking/v1/block-actions/{id}/set-to-optional - Set a block to optional. [BookingBlock-actionsByIdSet-to-optionalPut] -> 204 | W | req: id | body: SetBlockToOptionalModel
PUT /booking/v1/block-actions/{id}/start-optional - Convert an optional block to tentative when its booking window opens. [BookingBlock-actionsByIdStart-optionalPut] -> 204 | W | req: id | body: StartOptionalBlockModel
PUT /booking/v1/block-actions/{id}/wash - Wash a block. [BookingBlock-actionsByIdWashPut] -> 204 | W | req: id
### Booking
GET /booking/v1/bookings - Returns a list of all bookings, filtered by the specified parameters. [BookingBookingsGet] -> BookingListModel | R
POST /booking/v1/bookings - Creates a booking for one or more reservations. [BookingBookingsPost] -> BookingCreatedModel | W | body: CreateBookingModel
POST /booking/v1/bookings/$force - Creates a booking for one or more reservations regardless of availability or restrictions. [BookingBookings$forcePost] -> BookingCreatedModel | W | body: CreateBookingModel
GET /booking/v1/bookings/{id} - Returns a specific booking. [BookingBookingsByIdGet] -> BookingModel | R | req: id
PATCH /booking/v1/bookings/{id} - Allows to modify certain booking properties [BookingBookingsByIdPatch] -> 204 | W | req: id | body: Operation[]
POST /booking/v1/bookings/{id}/reservations - Add one or multiple reservations to an existing booking. [BookingBookingsByIdReservationsPost] -> ReservationsCreatedModel | W | req: id | body: AddReservationsModel
POST /booking/v1/bookings/{id}/reservations/$force - Add one or multiple reservations to an existing booking regardless of availability or restrictions. [BookingBookingsByIdReservations$forcePost] -> ReservationsCreatedModel | W | req: id | body: AddReservationsModel
### Group
GET /booking/v1/groups - Returns a list of all group bookings, filtered by the specified parameters. [BookingGroupsGet] -> GroupListModel | R
POST /booking/v1/groups - Creates a group booking. [BookingGroupsPost] -> GroupCreatedModel | W | body: CreateGroupModel
GET /booking/v1/groups/$count - Returns number of group bookings [BookingGroups$countGet] -> CountModel | R
GET /booking/v1/groups/{id} - Returns a specific group booking. [BookingGroupsByIdGet] -> GroupModel | R | req: id
DELETE /booking/v1/groups/{id} - Delete a certain group booking [BookingGroupsByIdDelete] -> 204 | D | req: id
PATCH /booking/v1/groups/{id} - Allows to modify certain group booking properties [BookingGroupsByIdPatch] -> 204 | W | req: id | body: Operation[]
HEAD /booking/v1/groups/{id} - Check if a certain group booking exists [BookingGroupsByIdHead] -> 200 | R | req: id
POST /booking/v1/groups/{id}/reservations - Add one or multiple reservations to an existing group booking using blocked inventory. [BookingGroupsByIdReservationsPost] -> ReservationsCreatedModel | W | req: id | body: PickUpReservationsModel
### Offer
GET /booking/v1/offer-index - Returns offers with rates and availabilities for the specified range. [BookingOffer-indexGet] -> TimeSliceListModel | R | req: ratePlanId,from,to,channelCode
GET /booking/v1/offers - Returns offers for one specific stay. [BookingOffersGet] -> StayOffersModel | R | req: propertyId,arrival,departure,adults
GET /booking/v1/rate-plan-offers - Returns offers for a specific rate plan. [BookingRate-plan-offersGet] -> StayOffersModel | R | req: ratePlanId,arrival,departure,adults
GET /booking/v1/service-offers - Returns service offers for one specific stay. [BookingService-offersGet] -> ServiceOffersModel | R | req: ratePlanId,arrival,departure,adults
### PaymentAccount
GET /booking/v1/payment-accounts - Returns a list of payment accounts based on the query parameters [BookingPayment-accountsGet] -> PaymentAccountV2ListModel | R
POST /booking/v1/payment-accounts/by-authorization - Creates payment account based on an existing authorization created prior externally with the Payment Service Provider [BookingPayment-accountsBy-authorizationPost] -> PaymentAccountCreatedModel | W | body: CreateAuthorizationPaymentAccountRequest
POST /booking/v1/payment-accounts/by-link - Creates a link to a payment form that allows guests to complete the payment account [BookingPayment-accountsBy-linkPost] -> PaymentAccountCreatedModel | W | body: CreatePaymentLinkPaymentAccountRequest
POST /booking/v1/payment-accounts/by-stored-payment-method - Creates payment account based on an existing authorization created prior externally with the Payment Service Provider [BookingPayment-accountsBy-stored-payment-methodPost] -> PaymentAccountCreatedModel | W | body: CreateStoredPaymentMethodAuthorizationPaymentAccountRequest
POST /booking/v1/payment-accounts/by-terminal - Creates payment account by using the terminal [BookingPayment-accountsBy-terminalPost] -> PaymentAccountCreatedModel | W | body: CreateTerminalPaymentAccountRequest
GET /booking/v1/payment-accounts/{id} - Returns a single payment account by ID [BookingPayment-accountsByIdGet] -> PaymentAccountV2Model | R | req: id
### PaymentAccountActions
PUT /booking/v1/payment-account-actions/{paymentAccountId}/cancel - Sets payment account status to Canceled [BookingPayment-account-actionsByPaymentAccountIdCancelPut] -> 204 | D | req: paymentAccountId
PUT /booking/v1/payment-account-actions/{paymentAccountId}/expire-payment-link - Expires the pending payment link with the payment provider and updates the status to Expired [BookingPayment-account-actionsByPaymentAccountIdExpire-payment-linkPut] -> 204 | W | req: paymentAccountId
### Reservation
GET /booking/v1/reservations - Returns a list of all reservations, filtered by the specified parameters. [BookingReservationsGet] -> ReservationListModel | R
GET /booking/v1/reservations/$count - Returns the number of reservations fulfilling the criteria specified in the parameters. [BookingReservations$countGet] -> CountModel | R
GET /booking/v1/reservations/{id} - Returns a specific reservation. [BookingReservationsByIdGet] -> ReservationModel | R | req: id
PATCH /booking/v1/reservations/{id} - Allows to modify certain reservation properties [BookingReservationsByIdPatch] -> 204 | W | req: id | body: Operation[]
GET /booking/v1/reservations/{id}/offers - Returns offers for one specific reservation. [BookingReservationsByIdOffersGet] -> ReservationStayOffersModel | R | req: id
GET /booking/v1/reservations/{id}/service-offers - Returns service offers for one specific reservation. [BookingReservationsByIdService-offersGet] -> ServiceOffersModel | R | req: id
GET /booking/v1/reservations/{id}/services - Returns the services booked for a specific reservation. [BookingReservationsByIdServicesGet] -> ReservationServiceListModel | R | req: id
DELETE /booking/v1/reservations/{id}/services - Removes a service from a reservation. [BookingReservationsByIdServicesDelete] -> 204 | D | req: id,serviceId
### ReservationActions
PUT /booking/v1/reservation-actions/{id}/add-city-tax - Adds the city tax to a reservation. [BookingReservation-actionsByIdAdd-city-taxPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/amend - Allows you to amend the stay details of a reservation [BookingReservation-actionsByIdAmendPut] -> 204 | W | req: id | body: DesiredStayDetailsModel
PUT /booking/v1/reservation-actions/{id}/amend/$force - Allows you to amend the stay details of a reservation regardless of availability or restrictions. [BookingReservation-actionsByIdAmend$forcePut] -> 204 | W | req: id | body: DesiredStayDetailsModel
PUT /booking/v1/reservation-actions/{id}/assign-unit - Assign a unit to a reservation. [BookingReservation-actionsByIdAssign-unitPut] -> AutoAssignedUnitListModel | W | req: id
PUT /booking/v1/reservation-actions/{id}/assign-unit/{unitId} - Assign a specific unit to a reservation. [BookingReservation-actionsByIdAssign-unitByUnitIdPut] -> AssignedUnitModel | W | req: id,unitId
PUT /booking/v1/reservation-actions/{id}/book-service - Book the service for a specific reservation. [BookingReservation-actionsByIdBook-servicePut] -> 204 | W | req: id | body: BookReservationServiceModel
PUT /booking/v1/reservation-actions/{id}/book-service/$force - Book the service for a specific reservation regardless of availability. [BookingReservation-actionsByIdBook-service$forcePut] -> 204 | W | req: id | body: BookReservationServiceModel
PUT /booking/v1/reservation-actions/{id}/cancel - Cancel a reservation. [BookingReservation-actionsByIdCancelPut] -> 204 | D | req: id
PUT /booking/v1/reservation-actions/{id}/checkin - Check-in of a reservation. [BookingReservation-actionsByIdCheckinPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/checkout - Check-out of a reservation. [BookingReservation-actionsByIdCheckoutPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/lock-unit - Lock unit assignment for a reservation. [BookingReservation-actionsByIdLock-unitPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/noshow - Set a reservation to No-show. [BookingReservation-actionsByIdNoshowPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/remove-city-tax - Removes the city tax from a reservation. [BookingReservation-actionsByIdRemove-city-taxPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/revert-checkin - Reverses the check-in of a reservation. [BookingReservation-actionsByIdRevert-checkinPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/unassign-units - Unassign units from a reservation. [BookingReservation-actionsByIdUnassign-unitsPut] -> 204 | W | req: id
PUT /booking/v1/reservation-actions/{id}/unlock-unit - Unlock unit assignment for a reservation. [BookingReservation-actionsByIdUnlock-unitPut] -> 204 | W | req: id
### Types
GET /booking/v1/types/sources - Returns a list of supported sources. [BookingTypesSourcesGet] -> SourceListModel | R
GET /booking/v1/types/{type}/allowed-values - Returns a list of values that a field of the specified type can take in the specified country. [BookingTypesByTypeAllowed-valuesGet] -> AllowedValueListModel | R | req: type,countryCode
