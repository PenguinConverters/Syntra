# PenguinConverters.Syntra.ActiveDirectory.Ldap.LdapClientVendor enum

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapClientVendor.cs line 6](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapClientVendor.cs#L6)

Identifies the LDAP client library a [`Connection`](../PenguinConverters.Syntra.ActiveDirectory/Connection.md) talks to the directory with.

```csharp
public enum LdapClientVendor
```

Implements: [IComparable](https://learn.microsoft.com/dotnet/api/system.icomparable "System.IComparable"), [IConvertible](https://learn.microsoft.com/dotnet/api/system.iconvertible "System.IConvertible"), [IFormattable](https://learn.microsoft.com/dotnet/api/system.iformattable "System.IFormattable"), [ISpanFormattable](https://learn.microsoft.com/dotnet/api/system.ispanformattable "System.ISpanFormattable")  

## Values

| Name | Value | Description |
|---|---|---|
| <a id="auto"></a>`Auto` | `0` | Chooses by operating system: [`LdapClientVendor.Microsoft`](#microsoft) on Windows, [`LdapClientVendor.Novell`](#novell) everywhere else. |
| <a id="microsoft"></a>`Microsoft` | `1` | The `System.DirectoryServices.Protocols` client. On Windows it binds with Negotiate or Kerberos, including as the account the process runs under. |
| <a id="novell"></a>`Novell` | `2` | The managed `Novell.Directory.Ldap` client. It needs no native LDAP library and supports LDAPS on every platform, and binds with a user name and password only. |
