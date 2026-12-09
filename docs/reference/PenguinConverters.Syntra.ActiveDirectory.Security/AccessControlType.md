# PenguinConverters.Syntra.ActiveDirectory.Security.AccessControlType enum

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Security](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Security/AccessControlType.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Security/AccessControlType.cs#L6)

Whether an access control entry grants or denies its rights.

```csharp
public enum AccessControlType
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="allow"></a>`Allow` | `0` | The rights are granted. |
| <a id="deny"></a>`Deny` | `1` | The rights are denied. |
