# GET /settings/v1/languages
SettingsLanguagesGet | service: settings | tag: Languages | kind: read
Summary: Get the language settings for the account
Get the language settings
Auth: oauth2, any of scopes: settings.read, setup.read, setup.manage, admin | fine-grained permission: core.languages.read

## Responses
200 Returns all the account languages. -> [LanguagesModel](../../schemas/settings/LanguagesModel.md)
- languages (array<[LanguageModel](../../schemas/settings/LanguageModel.md)>, req) - The languages for the account
  - code (string, req)
  - default (boolean, req)
  - mandatory (boolean, req)
204 No Content

## Errors
standard: 400 401 403 404 422 499 500 503 (see ../../errors.md)

Related: schemas: [LanguagesModel](../../schemas/settings/LanguagesModel.md)
