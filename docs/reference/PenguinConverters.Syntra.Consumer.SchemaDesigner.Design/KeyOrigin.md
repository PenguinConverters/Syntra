# PenguinConverters.Syntra.Consumer.SchemaDesigner.Design.KeyOrigin enum

Namespace: [PenguinConverters.Syntra.Consumer.SchemaDesigner.Design](README.md)  
Assembly: [PenguinConverters.Syntra.Consumer.SchemaDesigner](../assemblies/PenguinConverters.Syntra.Consumer.SchemaDesigner.md)  
Source: [Consumer.SchemaDesigner/Design/KeyOrigin.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Consumer.SchemaDesigner/Design/KeyOrigin.cs#L6)

Where the key of a proposal comes from.

```csharp
public enum KeyOrigin
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | No key was stated and no property identified every entity. |
| <a id="commandline"></a>`CommandLine` | `1` | The key was given on the command line. |
| <a id="configuration"></a>`Configuration` | `2` | The key was stated by the target section of the job configuration. |
| <a id="suggested"></a>`Suggested` | `3` | No key was stated; the designer picked the property that identified every entity. |
