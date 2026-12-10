# PenguinConverters.Syntra.ActiveDirectory.Security.SecurityInheritance enum

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Security](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Security/SecurityInheritance.cs line 7](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Security/SecurityInheritance.cs#L7)

The objects an access control entry applies to: the object holding it, the objects below it, or both.

```csharp
public enum SecurityInheritance
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="none"></a>`None` | `0` | The object itself only. |
| <a id="all"></a>`All` | `1` | The object and every object below it. |
| <a id="descendents"></a>`Descendents` | `2` | Every object below the object, but not the object itself. |
| <a id="selfandchildren"></a>`SelfAndChildren` | `3` | The object and its immediate children. |
| <a id="children"></a>`Children` | `4` | The immediate children of the object, but not the object itself. |
