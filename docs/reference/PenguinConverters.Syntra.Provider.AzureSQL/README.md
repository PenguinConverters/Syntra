# PenguinConverters.Syntra.Provider.AzureSQL namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Provider](Provider.md "PenguinConverters.Syntra.Provider.AzureSQL.Provider") | class | [PenguinConverters.Syntra.Provider.AzureSQL](../assemblies/PenguinConverters.Syntra.Provider.AzureSQL.md) | Azure SQL source provider that retrieves entities from SQL Server or Azure SQL Database. Supports full synchronization via SELECT queries and delta synchronization using an offset column (datetime) to track changes since the last sync run. |
| [ProviderBuilder](ProviderBuilder.md "PenguinConverters.Syntra.Provider.AzureSQL.ProviderBuilder") | class | [PenguinConverters.Syntra.Provider.AzureSQL](../assemblies/PenguinConverters.Syntra.Provider.AzureSQL.md) | Builds an Azure SQL [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance with SQL connection configuration, credentials, and offset-based delta state. |
