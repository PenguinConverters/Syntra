# PenguinConverters.Syntra.Provider.Tenable.Source.Plugin enum

Namespace: [PenguinConverters.Syntra.Provider.Tenable.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Tenable](../assemblies/PenguinConverters.Syntra.Provider.Tenable.md)  
Source: [Provider.Tenable/Source/Plugin.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Tenable/Source/Plugin.cs#L6)

Selects what is made of each row of an export.

```csharp
public enum Plugin
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | Each row becomes one record, with its columns as properties. |
| <a id="nessus"></a>`Nessus` | `1` | Each row is expanded into the observations its plugin output describes - one per certificate, cipher suite, SSH algorithm or SSH version - so that what a scan printed as text becomes queryable. |
