# integration (7 ops)
Back: [index.md](../index.md) | Op files: `../ops/integration/<opId>.md` | Schemas: `../schemas/integration/<Name>.md`
Line: `METHOD /path - summary [operationId] -> ResponseSchema | kind | req: params | body: Schema (?=optional)`

### UiIntegrations
GET /integration/v1/ui-integrations [IntegrationUi-integrationsGet] -> UiIntegrationListModel | R
GET /integration/v1/ui-integrations/{target} [IntegrationUi-integrationsByTargetGet] -> UiIntegrationListModel | R | req: target
POST /integration/v1/ui-integrations/{target} [IntegrationUi-integrationsByTargetPost] -> UiIntegrationCreatedModel | W | req: target | body: CreateUiIntegrationModel
GET /integration/v1/ui-integrations/{target}/{id} [IntegrationUi-integrationsByTargetByIdGet] -> UiIntegrationItemModel | R | req: target,id
PUT /integration/v1/ui-integrations/{target}/{id} [IntegrationUi-integrationsByTargetByIdPut] -> 200 | W | req: target,id | body: ReplaceUiIntegrationModel
DELETE /integration/v1/ui-integrations/{target}/{id} [IntegrationUi-integrationsByTargetByIdDelete] -> - | D | req: target,id
GET /integration/v1/ui-integrations/{target}/{id}/$test - Tests a private source integration. [IntegrationUi-integrationsByTargetById$testGet] -> UiIntegrationTestResultModel | R | req: target,id
