# PenguinConverters.Syntra.Api.Settings.DatabaseAuthenticationMode enum

Namespace: [PenguinConverters.Syntra.Api.Settings](README.md)  
Assembly: [PenguinConverters.Syntra.Api](../assemblies/PenguinConverters.Syntra.Api.md)  
Source: [Api/Settings/DatabaseAuthenticationMode.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Api/Settings/DatabaseAuthenticationMode.cs#L6)

The ways the identity of a caller is carried into the database session.

```csharp
public enum DatabaseAuthenticationMode
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="entraonbehalfof"></a>`EntraOnBehalfOf` | `0` | The bearer token of the caller is exchanged for a database token on behalf of that caller, and the session is opened with it. |
| <a id="kerberosdelegation"></a>`KerberosDelegation` | `1` | The Windows identity of the caller is impersonated while the session is opened, and Kerberos constrained delegation issues the ticket for the database. |
| <a id="sqlpassword"></a>`SqlPassword` | `2` | The session is opened with the user name and password of the SQL Server login the caller presented. |
