# GET /inventory/v1/properties
InventoryPropertiesGet | service: inventory | tag: Property | kind: read
Summary: Get a properties list
Get the list of properties.
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: core.properties.read

## Parameters
- status (query, array<string>, opt) enum: Test|Live - Filter result by property status
- includeArchived (query, boolean, opt) - Include archived properties in the result. If not set, or set to false, it only returns non-archived properties
- countryCode (query, array<string>, opt) - Filter result by country code
- pageNumber (query, integer, opt) [default 1] - Page number to retrieve. Default: 1. If the page has no items, the API returns 204 No Content.
- pageSize (query, integer, opt) [default 500] - Items per page. Default: 500. Maximum: 500.
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Return all properties. -> [PropertyListModel](../../schemas/inventory/PropertyListModel.md)
- properties (array<[PropertyItemModel](../../schemas/inventory/PropertyItemModel.md)>, req) - List of properties
  - id (string, req) - The property id
  - code (string, req) - The code for the property that can be shown in reports and table views
  - propertyTemplateId (string, null) - The id of the property used as a template while creating the property
  - isTemplate (boolean, req) - Whether the property can be used as a template for other properties
  - name (string, req) [len 1..] - The name for the property
  - description (string, null) - The description for the property
  - companyName (string, req) [len 1..] - The legal name of the company running the property.
  - managingDirectors (string, null) - The managing director(s) of the company, as they should appear on invoices
  - commercialRegisterEntry (string, req) [len 1..] - The entry in the Commercial Register of the company running the property, as it should appear on invoices
  - taxId (string, req) [len 1..] - The Tax-ID of the company running the property, as it should appear on invoices
  - location ([AddressModel](../../schemas/inventory/AddressModel.md), req)
  - bankAccount ([BankAccountModel](../../schemas/inventory/BankAccountModel.md))
  - paymentTerms (map<string,string>, req) - The payment terms used for all rate plans
  - timeZone (string, req) [len 1..] - The time zone name of the property from the IANA Time Zone Database. (see: https://en.wikipedia.org/wiki/List_of_tz_database_time_zones)
  - currencyCode (string, req) - The currency a property works with.
  - created (string(date-time), req) - Date of creation
  - status (string, req) enum: Test|Live - The status of the property
  - isArchived (boolean, req) - Is the property archived
  - actions (array<[ActionModel[PropertyAction,NotAllowedPropertyActionReason]](../../schemas/inventory/ActionModel_PropertyAction_NotAllowedPropertyActionReason.md)>, null) - The list of actions for this property
- count (integer(int64), req) - Total count of items
204 There are no properties found.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PropertyListModel](../../schemas/inventory/PropertyListModel.md) ; feeds: [AvailabilityPropertiesByIdGet](../availability/AvailabilityPropertiesByIdGet.md), [AvailabilityPropertiesByIdPatch](../availability/AvailabilityPropertiesByIdPatch.md), [AvailabilityServicesGet](../availability/AvailabilityServicesGet.md), [AvailabilityUnit-groupsGet](../availability/AvailabilityUnit-groupsGet.md), [AvailabilityUnitsGet](../availability/AvailabilityUnitsGet.md), [BookingGroupsPost](../booking/BookingGroupsPost.md), +54 more
