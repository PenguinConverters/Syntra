# PenguinConverters.Syntra.ActiveDirectory.Ldap.DirectoryRequestException class

Namespace: [PenguinConverters.Syntra.ActiveDirectory.Ldap](README.md)  
Assembly: [PenguinConverters.Syntra.ActiveDirectory](../assemblies/PenguinConverters.Syntra.ActiveDirectory.md)  
Source: [ActiveDirectory/Ldap/LdapModel.cs line 102](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L102)

The failure of a directory operation, independent of the LDAP client library that reported it.

```csharp
public class DirectoryRequestException : Exception
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception") → DirectoryRequestException  
Implements: [ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable "System.Runtime.Serialization.ISerializable")  

## Constructors

| Name | Description |
|---|---|
| [DirectoryRequestException(string, int, Exception)](#ctor-system-string-system-int32-system-exception) | Initializes a new instance of the [`DirectoryRequestException`](DirectoryRequestException.md) class. |

<a id="ctor-system-string-system-int32-system-exception"></a>

### DirectoryRequestException(string, int, Exception)

Initializes a new instance of the [`DirectoryRequestException`](DirectoryRequestException.md) class.

```csharp
public DirectoryRequestException(string message, int resultCode, Exception? innerException = null)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `message` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The description of the failure. |
| `resultCode` | [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32") | The LDAP result code, or [`DirectoryRequestException.Unknown`](#unknown). |
| `innerException` | [Exception](https://learn.microsoft.com/dotnet/api/system.exception "System.Exception")? | The exception raised by the LDAP client library. |

Source: [ActiveDirectory/Ldap/LdapModel.cs line 141](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L141)

## Fields

| Name | Description |
|---|---|
| [AttributeOrValueExists](#attributeorvalueexists) | The LDAP result code reported when a value being added is already present. |
| [EntryAlreadyExists](#entryalreadyexists) | The LDAP result code reported when an entry being created already exists. |
| [NoSuchAttribute](#nosuchattribute) | The LDAP result code reported when a requested attribute or value does not exist. |
| [NoSuchObject](#nosuchobject) | The LDAP result code reported when the addressed entry does not exist. |
| [Unknown](#unknown) | The result code used when the failure carries no LDAP result code of its own. |

<a id="attributeorvalueexists"></a>

### AttributeOrValueExists

The LDAP result code reported when a value being added is already present.

```csharp
public const int AttributeOrValueExists = 20
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 114](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L114)

<a id="entryalreadyexists"></a>

### EntryAlreadyExists

The LDAP result code reported when an entry being created already exists.

```csharp
public const int EntryAlreadyExists = 68
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 124](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L124)

<a id="nosuchattribute"></a>

### NoSuchAttribute

The LDAP result code reported when a requested attribute or value does not exist.

```csharp
public const int NoSuchAttribute = 16
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 109](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L109)

<a id="nosuchobject"></a>

### NoSuchObject

The LDAP result code reported when the addressed entry does not exist.

```csharp
public const int NoSuchObject = 32
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 119](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L119)

<a id="unknown"></a>

### Unknown

The result code used when the failure carries no LDAP result code of its own.

```csharp
public const int Unknown = -1
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 129](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L129)

## Properties

| Name | Description |
|---|---|
| [ResultCode](#resultcode) | Gets the LDAP result code of the failure, or [`DirectoryRequestException.Unknown`](#unknown) when none was reported. |

<a id="resultcode"></a>

### ResultCode

Gets the LDAP result code of the failure, or [`DirectoryRequestException.Unknown`](#unknown) when none was reported.

```csharp
public int ResultCode { get; }
```

**Type:** [int](https://learn.microsoft.com/dotnet/api/system.int32 "System.Int32")

Source: [ActiveDirectory/Ldap/LdapModel.cs line 154](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/ActiveDirectory/Ldap/LdapModel.cs#L154)
