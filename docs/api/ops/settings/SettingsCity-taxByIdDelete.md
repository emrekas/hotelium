# DELETE /settings/v1/city-tax/{id}
SettingsCity-taxByIdDelete | service: settings | tag: CityTax | kind: destructive
Summary: Delete a city tax
Use this call to delete a city tax.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.city_taxes.delete

## Parameters
- id (path, string, req) - The ID of the city tax to remove.

## Responses
204 Success.

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: needs: id <- [SettingsCity-taxGet](SettingsCity-taxGet.md), [SettingsCity-taxPost](SettingsCity-taxPost.md)
