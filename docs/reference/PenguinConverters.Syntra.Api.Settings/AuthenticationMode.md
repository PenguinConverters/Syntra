# PenguinConverters.Syntra.Api.Settings.AuthenticationMode enum

Namespace: [PenguinConverters.Syntra.Api.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Settings/AuthenticationMode.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Api/Settings/AuthenticationMode.cs#L6)

The ways a caller authenticates to the API.

```csharp
public enum AuthenticationMode
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="entra"></a>`Entra` | `0` | A bearer token issued by Microsoft Entra ID for the API. |
| <a id="negotiate"></a>`Negotiate` | `1` | Windows integrated authentication over the Negotiate scheme. |
| <a id="basic"></a>`Basic` | `2` | The user name and password of a SQL Server login, sent with HTTP Basic authentication. |
