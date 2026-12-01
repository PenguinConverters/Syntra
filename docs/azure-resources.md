# Syntra - Azure Resources Connector

`Provider.AzureResources` reads Azure Resource Manager. It is the generic REST provider with the
defaults of Azure set, so everything in
[connector-development.md](connector-development.md#restful-provider-inherited-source-connector)
applies to it.

## Walking from the top

Azure resources are reached from the top: a subscription leads to its resource groups, a resource
group to its resources. Each level is one entry under `Children`, to any depth. The `id` Azure
gives an object is the path it is addressed by, so a level names its endpoint relative to the
object above it.

```yaml
Source:
  Type: "PenguinConverters.Syntra.Provider.AzureResources"
  TenantId: "contoso.onmicrosoft.com"
  ClientId: "11111111-2222-3333-4444-555555555555"
  ClientSecret: { Value: "<ciphertext>", Protected: true }

  EndPoint: subscriptions
  Properties:
    subscription: "<%id%>"
    subscriptionId: "<%subscriptionId%>"
  Children:
    - EndPoint: "<%subscription%>/resourcegroups"
      Parameters: { api-version: "2021-04-01" }
      Properties:
        resourceGroupId: "<%id%>"
        resourceGroup: "<%name%>"
      Children:
        - EndPoint: "<%resourceGroupId%>/resources"
          Parameters: { api-version: "2021-04-01" }

Target:
  Type: "PenguinConverters.Syntra.Consumer.AzureSQL"
  TableName: "ARResource"
  PrimaryKeys:
    id:
    tenantId: "<%Source:TenantId%>"
```

A level hands down only what it declares under `Properties`. The subscription declares its `id`
as `subscription`, which addresses the resource groups, and its `subscriptionId`, which reaches
every resource. The resource group does the same for the resources below it. The columns `name`,
`type`, `location`, `resourceGroup` and `subscriptionId` of `ARResource` are filled by name and
need no entry. Placeholders, levels and the target mapping are described in
[configuration-mapping.md](configuration-mapping.md).

Only the deepest level is written, so one configuration fills one table. The resource groups get
a configuration of their own that ends one level earlier.

The first endpoint is where the walk starts and carries the identifier it starts from. To read
one subscription only, write it there - `subscriptions/<subscription id>/resourcegroups` - and
leave out the level above. Any list Azure Resource Manager offers can be the first level, that of
a management group included.

## Defaults

| Setting | Default | Applies to |
|---|---|---|
| `BaseUrl` | `https://management.azure.com` | the connector |
| `Authentication` | client credentials for `TenantId`, `ClientId`, `ClientSecret`, scope `<BaseUrl>/.default` | the connector |
| `ApiVersion` | `2020-01-01` | every level that sets no `api-version` under `Parameters` |
| `ResultPath` | `value` | every level |
| `IdentityProperty` | `id` | every level |
| `Pagination` | follows `nextLink` | every level |

A resource type that asks for another API version states it under `Parameters` of its level. An
endpoint that answers with one object rather than a collection sets `ResultPath: ""`.

Another cloud is reached by setting `BaseUrl`, and `Authentication.TokenEndPoint` where its sign-in
address differs.

## Incomplete runs

A level that cannot be read for one parent - a subscription the application may not list, for
instance - is logged and the run goes on with the others. The provider then reports errors: the
run is recorded as failed, and a full synchronization does not reconcile deletions, because what
was not read is not known to be gone.
