# PenguinConverters.Syntra.Provider.CMDB.Provider class

Namespace: [PenguinConverters.Syntra.Provider.CMDB](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.CMDB](../assemblies/PenguinConverters.Syntra.Provider.CMDB.md)  
Source: [Provider.CMDB/Provider.cs line 15](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Provider.cs#L15)

CMDB source provider, reading records from the CMDB REST API.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → [Provider](../PenguinConverters.Syntra.Provider.RESTful/Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

Retrieval, paging, the JWT session, delta filtering and deletion marking all come from [`Provider`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md) and are described by [`Configuration`](../PenguinConverters.Syntra.Provider.CMDB.Source/Configuration.md). What is left here is the one thing configuration cannot state: the API returns its timestamps as strings, and a value handler turns them into the type a consumer should store.

## Constructors

| Name | Description |
|---|---|
| [Provider()](#ctor) | Initializes a new instance of the [`Provider`](Provider.md) class. |

<a id="ctor"></a>

### Provider()

Initializes a new instance of the [`Provider`](Provider.md) class.

```csharp
public Provider()
```

Source: [Provider.CMDB/Provider.cs line 31](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Provider.cs#L31)

## Fields

| Name | Description |
|---|---|
| [TimestampFormat](#timestampformat) | Format the API renders a timestamp in. |

<a id="timestampformat"></a>

### TimestampFormat

Format the API renders a timestamp in.

```csharp
public const string TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.CMDB/Provider.cs line 22](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Provider.cs#L22)

## Methods

| Name | Description |
|---|---|
| [ReadConfiguration()](#readconfiguration) | Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it. |

<a id="readconfiguration"></a>

### ReadConfiguration()

Deserializes the raw configuration bytes to the configuration type this connector uses. A connector deriving its own configuration type overrides this to name it.

```csharp
protected override Configuration? ReadConfiguration()
```

**Returns:** [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration")? - The configuration, or `null` when none could be deserialized.

Overrides: [`Provider.ReadConfiguration`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md#readconfiguration)

Source: [Provider.CMDB/Provider.cs line 44](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.CMDB/Provider.cs#L44)
