# PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis namespace

[Syntra API reference](../README.md)

| Type | Kind | Assembly | Description |
|---|---|---|---|
| [Observation](Observation.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.Observation") | struct | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | What [`ValueClassifier`](ValueClassifier.md) found out about one property value. |
| [PropertyProfile](PropertyProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.PropertyProfile") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | What every value of one property looked like across the entities analysed. |
| [SourceProfile](SourceProfile.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.SourceProfile") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | What the entities of one source looked like: a profile of every property, and how well a stated key told the entities apart. |
| [ValueClassifier](ValueClassifier.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.ValueClassifier") | class | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | Tells what a property value holds. A string is read for what it carries - a number, a date, an identifier - because most sources deliver every value as text. |
| [ValueKind](ValueKind.md "PenguinConverters.Syntra.Consumer.SchemaDesigner.Analysis.ValueKind") | enum | [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md) | What a single property value holds, judged by its content rather than by the type it arrives in: a string that holds a date counts as a date. |
