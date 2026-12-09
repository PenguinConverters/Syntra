# PenguinConverters.Syntra.Core.Target namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Consumer](Consumer.md "PenguinConverters.Syntra.Core.Target.Consumer") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Abstract base implementation of [`IConsumer`](IConsumer.md) providing common functionality for configuration deserialization, logging, and credential disclosure. |
| [IConsumer](IConsumer.md "PenguinConverters.Syntra.Core.Target.IConsumer") | interface | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Defines a destination consumer that writes entities to an external system. |
| [IConsumerBuilder](IConsumerBuilder.md "PenguinConverters.Syntra.Core.Target.IConsumerBuilder") | interface | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Builds an [`IConsumer`](IConsumer.md) instance with the required dependencies. Each connector assembly implements this interface to provide its own builder. |
| [ISynchronizable](ISynchronizable.md "PenguinConverters.Syntra.Core.Target.ISynchronizable") | interface | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Provides entity-level synchronization support on the consumer side. Implement this interface on a consumer to receive per-entity update callbacks. |
