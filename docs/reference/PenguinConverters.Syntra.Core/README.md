# PenguinConverters.Syntra.Core namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Handler](Handler.md "PenguinConverters.Syntra.Core.Handler") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Orchestrates the synchronization pipeline between a source provider and a target consumer. Use [`HandlerBuilder`](HandlerBuilder.md) to create an instance. |
| [HandlerBuilder](HandlerBuilder.md "PenguinConverters.Syntra.Core.HandlerBuilder") | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Builds a [`Handler`](Handler.md) instance with all required dependencies. |
| [InstanceBuilder](InstanceBuilder-1.md "PenguinConverters.Syntra.Core.InstanceBuilder<T>")&lt;T&gt; | class | [PenguinConverters.Syntra.Core](../assemblies/PenguinConverters.Syntra.Core.md) | Dynamically loads connector assemblies and creates provider/consumer instances via reflection. Uses the Builder pattern to configure dependencies before building. |
