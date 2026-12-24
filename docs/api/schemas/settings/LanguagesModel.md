# settings/LanguagesModel
type: object | 1 op
With this request you can modify the language settings for the account

## Fields
- languages (array<[LanguageModel](LanguageModel.md)>, req) - The languages for the account

Example: {"languages":[{"code":"en","default":true,"mandatory":true},{"code":"de","default":false,"mandatory":false}]}

Used by (response): [SettingsLanguagesGet](../../ops/settings/SettingsLanguagesGet.md)
