# GET /inventory/v1/properties/{id}
InventoryPropertiesByIdGet | service: inventory | tag: Property | kind: read
Summary: Get a property
Get a property by id.
Auth: oauth2, any authenticated client (no scope required) | fine-grained permission: core.properties.read

## Parameters
- id (path, string, req) - The id of the property.
- languages (query, array<string>, opt) - 'all' or comma separated list of two-letter language codes (ISO Alpha-2)
- expand (query, array<string>, opt) enum: actions - List of all embedded resources that should be expanded in the response. Possible values are: actions. All other values will be silently ignored.

## Responses
200 Return all the property data. -> [PropertyModel](../../schemas/inventory/PropertyModel.md)
- id (string, req) - The property id
- code (string, req) - The code for the property that can be shown in reports and table views
- propertyTemplateId (string, null) - The id of the property used as a template while creating the property
- isTemplate (boolean, req) - Whether the property can be used as a template for other properties
- name (map<string,string>, req) - The name for the property
- description (map<string,string>, null) - The description for the property
- companyName (string, req) [len 1..] - The legal name of the company running the property.
- managingDirectors (string, null) - The managing director(s) of the company, as they should appear on invoices
- commercialRegisterEntry (string, req) [len 1..] - The entry in the Commercial Register of the company running the property, as it should appear on invoices
- taxId (string, req) [len 1..] - The Tax-ID of the company running the property, as it should appear on invoices
- location ([AddressModel](../../schemas/inventory/AddressModel.md), req)
  - addressLine1 (string, req) [len 1..]
  - addressLine2 (string, null)
  - postalCode (string, req) [len 1..]
  - city (string, req) [len 1..]
  - regionCode (string, null)
  - countryCode (string, req)
- bankAccount ([BankAccountModel](../../schemas/inventory/BankAccountModel.md))
  - iban (string, null)
  - bic (string, null)
  - bank (string, null)
- paymentTerms (map<string,string>, req) - The payment terms used for all rate plans
- timeZone (string, req) [len 1..] - The time zone name of the property from the IANA Time Zone Database. (see: https://en.wikipedia.org/wiki/List_of_tz_database_time_zones)
- currencyCode (string, req) - The currency a property works with.
- created (string(date-time), req) - Date of creation
- status (string, req) enum: Test|Live - The status of the property
- isArchived (boolean, req) - Is the property archived
- actions (array<[ActionModel[PropertyAction,NotAllowedPropertyActionReason]](../../schemas/inventory/ActionModel_PropertyAction_NotAllowedPropertyActionReason.md)>, null) - The list of actions for this property
  - action (string, req) enum: Delete|Archive|SetLive|Reset
  - isAllowed (boolean, req)
  - reasons (array<[ActionReasonModel[NotAllowedPropertyActionReason]](../../schemas/inventory/ActionReasonModel_NotAllowedPropertyActionReason.md)>, null)

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [PropertyModel](../../schemas/inventory/PropertyModel.md) ; needs: id <- [InventoryPropertiesGet](InventoryPropertiesGet.md), [InventoryPropertiesPost](InventoryPropertiesPost.md)
