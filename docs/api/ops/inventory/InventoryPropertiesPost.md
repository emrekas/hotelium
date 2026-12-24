# POST /inventory/v1/properties
InventoryPropertiesPost | service: inventory | tag: Property | kind: write
Summary: Creates a property
Use this call to create a new property.
Auth: oauth2, any of scopes: properties.create, setup.manage, admin | fine-grained permission: core.properties.create

## Parameters
- Idempotency-Key (header, string, opt) - Unique key for safely retrying requests without accidentally performing the same operation twice. We'll always send back the same response for requests made with the same key, and keys can't be reused with different request parameters. Keys expire after 24 hours.

## Request body (required): [CreatePropertyModel](../../schemas/inventory/CreatePropertyModel.md)
- code (string, req) [len 3..10, pattern ^[a-zA-Z0-9_]*$] - The code for the property that can be shown in reports and table views
- name (map<string,string>, req) - The name for the property
- companyName (string, req) [len 1..] - The legal name of the company running the property.
- managingDirectors (string, null) - The managing director(s) of the company, as they should appear on invoices
- commercialRegisterEntry (string, req) [len 1..] - The entry in the Commercial Reigster of the company running the property, as it should appear on invoices
- taxId (string, req) [len 1..] - The Tax-ID of the company running the property, as it should appear on invoices
- description (map<string,string>, null) - The description for the property
- location ([CreateAddressModel](../../schemas/inventory/CreateAddressModel.md), req)
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null) [len 2..6] - The ISO 3166-2 code
  - countryCode (string, req) [len 2..2] - The country code, in ISO 3166-1 alpha-2 code
- bankAccount ([BankAccountModel](../../schemas/inventory/BankAccountModel.md))
  - iban (string, null)
  - bic (string, null)
  - bank (string, null)
- paymentTerms (map<string,string>, req) - The payment terms used for all rate plans
- timeZone (string, req) [len 1..] - The time zone name of the property from the IANA Time Zone Database. (see: https://en.wikipedia.org/wiki/List_of_tz_database_time_zones)
- defaultCheckInTime (string, req) - The default check-in time
- defaultCheckOutTime (string, req) - The default check-out time
- currencyCode (string, req) - The currency a property works with.

## Responses
201 Creation of the new property was successful. -> [PropertyCreatedModel](../../schemas/inventory/PropertyCreatedModel.md) [headers: Location]
- id (string, req) - The property id

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [CreatePropertyModel](../../schemas/inventory/CreatePropertyModel.md), [PropertyCreatedModel](../../schemas/inventory/PropertyCreatedModel.md) ; also used by: CreatePropertyModel: [InventoryProperty-actionsByIdClonePost](InventoryProperty-actionsByIdClonePost.md) | PropertyCreatedModel: [InventoryProperty-actionsByIdClonePost](InventoryProperty-actionsByIdClonePost.md) ; needs: body.taxId <- [BookingBookingsGet](../booking/BookingBookingsGet.md), [BookingGroupsGet](../booking/BookingGroupsGet.md), [InventoryPropertiesGet](InventoryPropertiesGet.md) ; feeds: [AvailabilityPropertiesByIdGet](../availability/AvailabilityPropertiesByIdGet.md), [AvailabilityPropertiesByIdPatch](../availability/AvailabilityPropertiesByIdPatch.md), [AvailabilityServicesGet](../availability/AvailabilityServicesGet.md), [AvailabilityUnit-groupsGet](../availability/AvailabilityUnit-groupsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [BookingGroupsPost](../booking/BookingGroupsPost.md), +53 more
