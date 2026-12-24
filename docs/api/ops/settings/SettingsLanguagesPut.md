# PUT /settings/v1/languages
SettingsLanguagesPut | service: settings | tag: Languages | kind: write
Summary: Replaces the language settings for the account
Use this call to modify the language settings of the account.
Auth: oauth2, any of scopes: settings.manage, setup.manage, admin | fine-grained permission: core.languages.modify

## Request body (required): [ReplaceLanguagesModel](../../schemas/settings/ReplaceLanguagesModel.md)
- languages (array<[ReplaceLanguageModel](../../schemas/settings/ReplaceLanguageModel.md)>, req) - The languages for the account
  - code (string, req) [len 2..2]
  - mandatory (boolean, req)

## Responses
204 Replace of the language settings was successful.

## Errors
standard: 400 401 403 404 415 422 499 500 503 (see ../../errors.md)

Related: schemas: [ReplaceLanguagesModel](../../schemas/settings/ReplaceLanguagesModel.md)
