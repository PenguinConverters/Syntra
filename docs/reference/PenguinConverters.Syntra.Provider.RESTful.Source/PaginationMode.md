# PenguinConverters.Syntra.Provider.RESTful.Source.PaginationMode enum

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/PaginationMode.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.RESTful/Source/PaginationMode.cs#L6)

Selects how the next page of a collection is requested.

```csharp
public enum PaginationMode
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | The response is the whole collection and no further request is made. |
| <a id="nextlink"></a>`NextLink` | `1` | The response carries the absolute or relative URL of the next page, as an OData `@odata.nextLink` or a HAL `_links.next` does. |
| <a id="token"></a>`Token` | `2` | The response carries an opaque token that is sent back as a query parameter to request the next page. |
| <a id="offset"></a>`Offset` | `3` | Pages are addressed by a record offset that advances by the page size until a short page arrives. |
| <a id="page"></a>`Page` | `4` | Pages are addressed by an incrementing page number until a short page arrives. |
