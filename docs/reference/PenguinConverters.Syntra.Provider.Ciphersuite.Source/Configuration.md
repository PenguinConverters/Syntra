# PenguinConverters.Syntra.Provider.Ciphersuite.Source.Configuration class

Namespace: [PenguinConverters.Syntra.Provider.Ciphersuite.Source](README.md)  
Assembly: [PenguinConverters.Syntra.Provider.Ciphersuite](../assemblies/PenguinConverters.Syntra.Provider.Ciphersuite.md)  
Source: [Provider.Ciphersuite/Source/Configuration.cs line 14](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Source/Configuration.cs#L14)

Configuration for the cipher suite source provider.

```csharp
public class Configuration : Configuration
```

Inheritance: [object](https://learn.microsoft.com/dotnet/api/system.object "System.Object") → [Configuration](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md "PenguinConverters.Syntra.Provider.RESTful.Source.Configuration") → Configuration  

## Remarks

The catalogue is a public reference API: it takes no credentials, returns its whole collection in one response, and carries no notion of a record being modified or removed. What it does do is key each cipher suite by its IANA name rather than carrying that name as a property, which [`Provider`](../PenguinConverters.Syntra.Provider.Ciphersuite/Provider.md) unwraps.

## Constructors

| Name | Description |
|---|---|
| [Configuration()](#ctor) | Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the cipher suite catalogue needs. Every one of them may be overridden by the configuration file. |

<a id="ctor"></a>

### Configuration()

Initializes a new instance of the [`Configuration`](Configuration.md) class with the defaults the cipher suite catalogue needs. Every one of them may be overridden by the configuration file.

```csharp
public Configuration()
```

Source: [Provider.Ciphersuite/Source/Configuration.cs line 36](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Source/Configuration.cs#L36)

## Fields

| Name | Description |
|---|---|
| [DefaultIdentityProperty](#defaultidentityproperty) | Property the IANA name is stamped onto once it has been lifted out of the wrapper. |
| [DefaultResultPath](#defaultresultpath) | Path to the collection within the response. |

<a id="defaultidentityproperty"></a>

### DefaultIdentityProperty

Property the IANA name is stamped onto once it has been lifted out of the wrapper.

```csharp
public const string DefaultIdentityProperty = "iana_name"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Ciphersuite/Source/Configuration.cs line 26](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Source/Configuration.cs#L26)

<a id="defaultresultpath"></a>

### DefaultResultPath

Path to the collection within the response.

```csharp
public const string DefaultResultPath = "ciphersuites"
```

**Type:** [string](https://learn.microsoft.com/dotnet/api/system.string "System.String")

Source: [Provider.Ciphersuite/Source/Configuration.cs line 21](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Source/Configuration.cs#L21)

## Methods

| Name | Description |
|---|---|
| [ApplyDefaults()](#applydefaults) | Re-applies this connector's defaults after a configuration file has been deserialized over it. |

<a id="applydefaults"></a>

### ApplyDefaults()

Re-applies this connector's defaults after a configuration file has been deserialized over it.

```csharp
public override void ApplyDefaults()
```

Overrides: [`Configuration.ApplyDefaults`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#applydefaults)

**Remarks**

A deserializer fills an object it is given rather than merging into one, so a nested section a configuration file mentions arrives whole and replaces what the constructor put there. A file naming nothing but a username and a password under [`Configuration.Authentication`](../PenguinConverters.Syntra.Provider.RESTful.Source/Configuration.md#authentication) would therefore also silently discard the authentication mode the connector defaults to, and its requests would go out anonymous.

A derived configuration overrides this to restore the defaults of any nested section it sets, filling in only what is still unset so that a configured value always wins. It runs once, after deserialization, whichever serializer the host uses.

Source: [Provider.Ciphersuite/Source/Configuration.cs line 46](https://github.com/PenguinConverters/Syntra/blob/1.0.20.0/Provider.Ciphersuite/Source/Configuration.cs#L46)
