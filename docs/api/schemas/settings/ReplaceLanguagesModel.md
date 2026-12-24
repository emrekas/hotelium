# settings/ReplaceLanguagesModel
type: object | 1 op
With this request you can modify the language settings for the account

## Fields
- languages (array<[ReplaceLanguageModel](ReplaceLanguageModel.md)>, req) - The languages for the account

Example: {"languages":[{"code":"en","mandatory":true},{"code":"de","mandatory":false}]}

Used by (request): [SettingsLanguagesPut](../../ops/settings/SettingsLanguagesPut.md)
