# PenguinConverters.Syntra.Lease.DataKey record struct

Namespace: [PenguinConverters.Syntra.Lease](README.md)  
Assembly: [PenguinConverters.Syntra.Lease](../assemblies/PenguinConverters.Syntra.Lease.md)  
Source: [Lease/DataKey.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataKey.cs#L11)

The names the data of a synchronization can be kept under. Each store takes the one that fits it: the file store the name of the configuration file, the Azure blob store the object namespace.

```csharp
public readonly record struct DataKey : IEquatable<DataKey>
```

Implements: [IEquatable](https://learn.microsoft.com/dotnet/api/system.iequatable-1 "System.IEquatable<T>")&lt;[DataKey](DataKey.md "PenguinConverters.Syntra.Lease.DataKey")&gt;  

## Constructors

| Name | Description |
|---|---|
| [DataKey(string, string)](#ctor-system-string-system-string) | The names the data of a synchronization can be kept under. Each store takes the one that fits it: the file store the name of the configuration file, the Azure blob store the object namespace. |

<a id="ctor-system-string-system-string"></a>

### DataKey(string, string)

The names the data of a synchronization can be kept under. Each store takes the one that fits it: the file store the name of the configuration file, the Azure blob store the object namespace.

```csharp
public DataKey(string ConfigurationName, string ObjectNamespace)
```

**Parameters**

| Name | Type | Description |
|---|---|---|
| `ConfigurationName` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The name of the configuration file without its extension, usable as a file name. |
| `ObjectNamespace` | [string](https://learn.microsoft.com/dotnet/api/system.string "System.String") | The `ObjectNamespace` of the configuration; a configuration that sets none falls back to the name of its file. |

Source: [Lease/DataKey.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataKey.cs#L11)

## Properties

| Name | Description |
|---|---|
| [ConfigurationName](#configurationname) | The name of the configuration file without its extension, usable as a file name. |
| [ObjectNamespace](#objectnamespace) | The `ObjectNamespace` of the configuration; a configuration that sets none falls back to the name of its file. |

<a id="configurationname"></a>

### ConfigurationName

The name of the configuration file without its extension, usable as a file name.

```csharp
public string ConfigurationName { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/DataKey.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataKey.cs#L11)

<a id="objectnamespace"></a>

### ObjectNamespace

The `ObjectNamespace` of the configuration; a configuration that sets none falls back to the name of its file.

```csharp
public string ObjectNamespace { get; init; }
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Lease/DataKey.cs line 11](https://github.com/PenguinConverters/Syntra/blob/1.0.19.0/Lease/DataKey.cs#L11)
