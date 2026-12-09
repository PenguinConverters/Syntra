# PenguinConverters.Syntra.Core.Source namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [IProvider](IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider") | interface | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Defines a source data provider that retrieves entities from an external system. |
| [IProviderBuilder](IProviderBuilder.md "PenguinConverters.Syntra.Core.Source.IProviderBuilder") | interface | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Builds an [`IProvider`](IProvider.md) instance with the required dependencies. Each connector assembly implements this interface to provide its own builder. |
| [ISynchronizable](ISynchronizable.md "PenguinConverters.Syntra.Core.Source.ISynchronizable") | interface | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Provides entity-level synchronization support on the source side. Implement this interface on a provider to receive per-entity update callbacks. |
| [PropertySelection](PropertySelection.md "PenguinConverters.Syntra.Core.Source.PropertySelection") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Names with a meaning of their own in the property selection passed to [`IProvider.RetrieveAsync`](IProvider.md#retrieveasync-system-collections-generic-ienumerable-system-string-system-threading-cancellationtoken). |
| [Provider](Provider.md "PenguinConverters.Syntra.Core.Source.Provider") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Abstract base implementation of [`IProvider`](IProvider.md) providing common functionality for configuration deserialization, logging, and credential disclosure. |
