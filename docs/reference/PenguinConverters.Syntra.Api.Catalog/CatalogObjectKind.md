# PenguinConverters.Syntra.Api.Catalog.CatalogObjectKind enum

Namespace: [PenguinConverters.Syntra.Api.Catalog](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Catalog/CatalogObjectKind.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Catalog/CatalogObjectKind.cs#L6)

The kinds of database object the API exposes.

```csharp
public enum CatalogObjectKind
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="table"></a>`Table` | `0` | A table. |
| <a id="view"></a>`View` | `1` | A view. |
| <a id="inlinefunction"></a>`InlineFunction` | `2` | An inline table-valued function, which the optimiser merges into the statement reading it. |
| <a id="multistatementfunction"></a>`MultiStatementFunction` | `3` | A multi-statement table-valued function, which materialises its result before it is read. |
| <a id="procedure"></a>`Procedure` | `4` | A stored procedure. |
