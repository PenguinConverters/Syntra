# PenguinConverters.Syntra.Consumer.SchemaDesigner namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Configuration](Configuration.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Configuration") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | The settings of the schema designer. It reads the target section of a job configuration, so the table name and key a job already states are used, and takes its own settings from the command line of the host. |
| [Consumer](Consumer.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Consumer") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | A consumer that writes nothing to a target. It reads every entity of one source, profiles the values of each property, and reports the schema it recommends for them: an assistant for the person who designs the table, not a tool that creates it. |
| [ConsumerBuilder](ConsumerBuilder.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.ConsumerBuilder") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | Builds the schema designer [`IConsumer`](../PenguinConverters.Syntra.Core.Target/IConsumer.md) from the target section of a job and the settings a host adds to it. |
| [StatedProperty](StatedProperty.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.StatedProperty") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | A column the target section of a job configuration states, as a table consumer reads it. |
