# PenguinConverters.Syntra.Provider.ServiceNow namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Provider](Provider.md "PenguinConverters.Syntra.Provider.ServiceNow.Provider") | class | [PenguinConverters.Syntra.Provider.ServiceNow](../assemblies/PenguinConverters.Syntra.Provider.ServiceNow.md) | ServiceNow source provider that retrieves entities via the ServiceNow REST API. Authenticates using JWT (OAuth client credentials) and supports delta synchronization based on a DateTime offset tracking the "Modified Date" field. |
| [ProviderBuilder](ProviderBuilder.md "PenguinConverters.Syntra.Provider.ServiceNow.ProviderBuilder") | class | [PenguinConverters.Syntra.Provider.ServiceNow](../assemblies/PenguinConverters.Syntra.Provider.ServiceNow.md) | Builds a ServiceNow [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance with REST API client configuration, JWT credentials, and DateTime offset state. |
