# PenguinConverters.Syntra.Provider.Oracle namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Provider](Provider.md "PenguinConverters.Syntra.Provider.Oracle.Provider") | class | [PenguinConverters.Syntra.Provider.Oracle](../assemblies/PenguinConverters.Syntra.Provider.Oracle.md) | Oracle source provider that reads the rows of a table or view, one entity per row. A full run reads every row the clause admits. A delta run reads the rows whose offset column lies above the highest value the previous run read. Every run stores the highest value it read, and a configured deleted column delivers the rows it marks as deleted. |
| [ProviderBuilder](ProviderBuilder.md "PenguinConverters.Syntra.Provider.Oracle.ProviderBuilder") | class | [PenguinConverters.Syntra.Provider.Oracle](../assemblies/PenguinConverters.Syntra.Provider.Oracle.md) | Builds an Oracle [`IProvider`](../PenguinConverters.Syntra.Core.Source/IProvider.md) instance from its configuration, credentials and the offset of the previous run. |
