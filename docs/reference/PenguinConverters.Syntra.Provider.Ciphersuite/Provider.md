# PenguinConverters.Syntra.Provider.Ciphersuite.Provider class

Namespace: [PenguinConverters.Syntra.Provider.Ciphersuite](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Ciphersuite](../assemblies/PenguinConverters.Syntra.Provider.Ciphersuite.md)  
Source: [Provider.Ciphersuite/Provider.cs line 19](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Provider.cs#L19)

Cipher suite source provider, reading the TLS cipher suite catalogue.

```csharp
public class Provider : Provider
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Provider](../PenguinConverters.Syntra.Core.Source/Provider.md "PenguinConverters.Syntra.Core.Source.Provider") → [Provider](../PenguinConverters.Syntra.Provider.RESTful/Provider.md "PenguinConverters.Syntra.Provider.RESTful.Provider") → Provider  
Implements: [IProvider](../PenguinConverters.Syntra.Core.Source/IProvider.md "PenguinConverters.Syntra.Core.Source.IProvider"), [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable "System.IDisposable")  

## Remarks

The catalogue keys each cipher suite by its IANA name instead of carrying that name as a property, so a record arrives wrapped:

```csharp
{ "ciphersuites": [ { "TLS_AES_256_GCM_SHA384": { "security": "recommended", ... } } ] }
```

An entry transform unwraps it and stamps the key back on as a property, which is the one thing configuration cannot express. Everything else - retrieval, the anonymous request, the response path - comes from [`Provider`](../PenguinConverters.Syntra.Provider.RESTful/Provider.md).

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

Source: [Provider.Ciphersuite/Provider.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Provider.cs#L26)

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

Source: [Provider.Ciphersuite/Provider.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Provider.cs#L36)
