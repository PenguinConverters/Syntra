# PenguinConverters.Syntra.Consumer.SchemaDesigner.Output namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [ReportWriter](ReportWriter.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Output.ReportWriter") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | Writes a proposal as a report for a person: what the source delivered, property by property, and the type recommended for each, named without reference to any target system. |
| [SqlServerWriter](SqlServerWriter.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Output.SqlServerWriter") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | Writes a proposal as a Microsoft SQL Server table definition a person takes over and adapts: the table with the standard columns of a synchronized table, its internal primary key, the unique constraint on the anchor, the trigger that keeps its update stamp, and the target section that fills it. |
