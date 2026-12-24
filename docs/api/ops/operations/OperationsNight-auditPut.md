# PUT /operations/v1/night-audit
OperationsNight-auditPut | service: operations | tag: Operations | kind: write
Summary: Performs the night audit for one property.
The night audit will post all charges for services that were delivered on the past business day in the folio and set all occupied rooms to 'Dirty'
Auth: oauth2, any of scopes: operations.manage, operations.trigger-night-audit, admin | fine-grained permission: core.night_audit.create

## Parameters
- propertyId (query, string, req) - The property the night audit should be performed for
- setReservationsToNoShow (query, boolean, opt) - Flag if reservations in the state confirmed, which should have been checked in by now, should be marked as no show. The default value is true and we strongly advise against setting it to false, because different reports rely on setting reservations which were not checked in correctly to no show.

## Responses
204 Success.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: propertyId <- [InventoryPropertiesGet](../inventory/InventoryPropertiesGet.md), [InventoryPropertiesPost](../inventory/InventoryPropertiesPost.md)
