# PenguinConverters.Syntra.ActiveDirectory.Ldap.AttributeOperation enum

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapModel.cs line 70](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/ActiveDirectory/Ldap/LdapModel.cs#L70)

Identifies what a change does to the values of one attribute.

```csharp
public enum AttributeOperation
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="add"></a>`Add` | `0` | Adds the values to those the attribute already holds. |
| <a id="replace"></a>`Replace` | `1` | Replaces every value of the attribute; with no values the attribute is removed. |
| <a id="delete"></a>`Delete` | `2` | Removes the values from the attribute; with no values the attribute is removed. |
