# PenguinConverters.Syntra.Provider.RESTful.Source.TokenRequestFormat enum

Namespace: [PenguinConverters.Syntra.Provider.RESTful.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.RESTful](../assemblies/PenguinConverters.Syntra.Provider.RESTful.md)  
Source: [Provider.RESTful/Source/TokenRequestFormat.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Provider.RESTful/Source/TokenRequestFormat.cs#L6)

Selects how the credentials of a token or login request are encoded.

```csharp
public enum TokenRequestFormat
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="form"></a>`Form` | `0` | `application/x-www-form-urlencoded`, which is what an OAuth 2.0 token endpoint expects. |
| <a id="json"></a>`Json` | `1` | `application/json`, for APIs that take their login payload as a JSON object. |
