# account/AccountItemModel
type: object | 1 op

## Fields
- code (string, req) - The code for the account that can be shown in reports and table views
- name (string, req) [len 1..] - The name for the account, which usually should be the company name
- description (string, null) - The description for the account
- type (string, req) enum: Trial|Live|Suspended|Development - Type of the account

Nested in: [AccountListModel](AccountListModel.md)
Reaches 1 operation(s) through nesting; run `tools/spec uses account/AccountItemModel`
